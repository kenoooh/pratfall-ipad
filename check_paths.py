import re
from pathlib import Path
root=Path(__file__).resolve().parent/'godot_proj'
def check():
    files={p.relative_to(root).as_posix():p for p in root.rglob('*') if '.godot' not in p.parts}
    lower={k.lower():k for k in files}
    errors=[]
    for name,p in files.items():
        if p.suffix not in ['.cs','.gd','.tscn','.tres'] and name!='project.godot': continue
        for m in re.finditer(r"""(["'])res://((?:(?!\1)[^\n])+)\1""",p.read_text(errors='replace')):
            key=m[2].rstrip(chr(92)).rstrip('/')
            if key and key not in files and not any(c in key for c in '{}%*'):
                errors.append(f'{name}: {key} -> {lower.get(key.lower(),"missing")}')
    return sorted(set(errors))
if __name__=='__main__':
    errors=check()
    print(*errors,sep='\n')
    raise SystemExit(bool(errors))
