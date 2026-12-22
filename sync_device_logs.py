import subprocess as sp, sys, shutil
from pathlib import Path
d=Path(__file__).resolve().parent/'logs_device'
d.mkdir(exist_ok=True)
def show(p):
    print(p,flush=True)
    if shutil.which('code'): sp.Popen([shutil.which('code'),str(p)])
if sys.argv[1:]==['android']:
    p=d/'android_logcat.txt'
    with p.open('wb') as f: sp.run(['adb','logcat','-d','-s','godot:*','DEBUG:*','libc:*'],stdout=f,check=True)
    show(p)
elif sys.argv[1:]==['ios']:
    sp.run(['pymobiledevice3','crash','pull',str(d)])
    reports=list(d.rglob('*.ips'))
    if reports: show(max(reports,key=lambda x:x.stat().st_mtime))
    p=d/'ios_syslog.txt'
    with p.open('ab') as f:
        show(p)
        sp.run(['pymobiledevice3','syslog','live','-m','Pratfall'],stdout=f,check=True)
else: sys.exit('python sync_device_logs.py ios | android')
