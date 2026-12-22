from check_paths import root, check
import platform, re, subprocess as sp, sys
from pathlib import Path

d = root.parent / "logs_device"
d.mkdir(exist_ok=True)
failures = []
report = []
path_errors = check()
report += path_errors
print(f"path audit: {len(path_errors)}", flush=True)

settings = (root / "project.godot").read_text(errors="replace")
for required in ("textures/vram_compression/import_etc2_astc=true",
                 "textures/vram_compression/import_s3tc_bptc.mobile=false"):
    if required not in settings:
        failures.append(f"missing mobile texture setting: {required}")

static_findings = []
for p in root.rglob("*"):
    if not p.is_file() or ".godot" in p.parts:
        continue
    n = p.relative_to(root)
    if p.suffix in {".cs", ".gd", ".tres", ".tscn", ".gdshader", ".import", ".godot"}:
        s = p.read_text(errors="replace")
        pattern = r"Assembly\.Load|Reflection\.Emit|DllImport\(.*(?:kernel32|user32|winmm|steam_api)|volumetric_fog_enabled = true|sdfgi_enabled = true|ssr_enabled = true|compute_pipeline_create"
        for m in re.finditer(pattern, s, re.I):
            static_findings.append(f"{n}:{s.count(chr(10), 0, m.start()) + 1}: {m.group(0)}")
    if p.suffix.lower() == ".png":
        try:
            with p.open("rb") as f:
                h = f.read(24)
            if h.startswith(b"\x89PNG") and max(int.from_bytes(h[i:i+4], "big") for i in (16, 20)) > 2048:
                static_findings.append(f"large texture {n}")
        except OSError:
            pass
report += static_findings
print(f"static compatibility findings: {len(static_findings)}", flush=True)

godot = next((root.parent / "_tools/godot").rglob("*console.exe"), None)
if godot:
    log = d / "godot_editor.log"
    with log.open("wb") as f:
        rc = sp.run([str(godot), "--headless", "--path", str(root), "--editor", "--quit"],
                    stdout=f, stderr=sp.STDOUT, timeout=240).returncode
    lines = log.read_text(errors="replace").splitlines()
    errors = [x for x in lines if re.search(r"SCRIPT ERROR:|Parse Error|Failed to load script", x, re.I)]
    report += errors
    print(f"Godot project parse: exit={rc}, script errors={len(errors)}", flush=True)
    if rc or errors:
        failures.append("Godot project parse")
else:
    report.append("Godot editor unavailable, project parse deferred")

for platform_name, rid, extra in [
    ("ios-managed", "", ["-p:TargetFramework=net9.0", "-p:DefineConstants=IOS", "-p:PublishAot=false", "-p:UseNativeAOTRuntime=false"]),
    ("android-managed", "android-arm64", ["-p:GodotTargetPlatform=android"]),
]:
    opts = ["Pratfall.csproj", "-c", "ExportRelease", *(["-r", rid] if rid else []), *extra]
    restore_opts = [x for x in opts if x not in ("-c", "ExportRelease")]
    restore = sp.run(["dotnet", "restore", "-p:Configuration=ExportRelease", *restore_opts], cwd=root, capture_output=True, text=True, timeout=300)
    build = sp.run(["dotnet", "build", *opts, "--no-restore", "-v:q"], cwd=root, capture_output=True, text=True, timeout=300) if restore.returncode == 0 else restore
    lines = (restore.stdout + restore.stderr + build.stdout + build.stderr).splitlines()
    errors = [x for x in lines if re.search(r"error [A-Z]+\d+|IL[23]\d{3}", x, re.I)]
    (d / f"{platform_name}.log").write_text("\n".join(lines), encoding="utf8")
    print(f"{platform_name}: restore/build exit={build.returncode}, errors={len(errors)}", flush=True)
    report += errors
    if build.returncode or errors:
        failures.append(platform_name)

if platform.system() == "Darwin":
    opts = ["Pratfall.csproj", "-c", "ExportRelease", "-r", "ios-arm64", "--self-contained",
            "-p:GodotTargetPlatform=ios", "-p:PublishAot=true", "-p:NativeLib=Shared"]
    p = sp.run(["dotnet", "publish", *opts, "-v:q"], cwd=root, capture_output=True, text=True, timeout=900)
    lines = (p.stdout + p.stderr).splitlines()
    errors = [x for x in lines if re.search(r"error [A-Z]+\d+|IL[23]\d{3}", x, re.I)]
    report += errors
    print(f"ios NativeAOT: exit={p.returncode}, errors={len(errors)}", flush=True)
    if p.returncode or errors:
        failures.append("ios NativeAOT")
else:
    report.append("iOS NativeAOT/link/signature checks deferred to macOS CI. Windows cannot link ios-arm64 runtime.")
    print("iOS NativeAOT: deferred to macOS CI", flush=True)

if len(sys.argv) > 1:
    app = Path(sys.argv[1]).resolve()
    for p in [app, *app.rglob("*.framework"), *app.rglob("*.dylib")]:
        result = sp.run(["codesign", "--verify", "--strict", str(p)], capture_output=True, text=True)
        if result.returncode:
            failures.append(f"signature: {p}")
            report.append(result.stderr.strip())
else:
    report.append("code signature validation deferred until an iOS .app exists")

(d / "audit.txt").write_text("\n".join(report + failures), encoding="utf8")
print(f"audit complete: failures={len(failures)}", flush=True)
sys.exit(bool(failures))
