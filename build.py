"""Build with Mono mcs against the user's own SPT assemblies; never deploys."""
import argparse
import os
from pathlib import Path
import subprocess

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('--spt-root', type=Path, required=True)
parser.add_argument('--netstandard', type=Path,
                    default=Path('/usr/lib/mono/4.7.2-api/Facades/netstandard.dll'))
parser.add_argument('--test', action='store_true')
args = parser.parse_args()
source = Path(__file__).resolve().parent
output = source / 'build'
output.mkdir(exist_ok=True)
managed = args.spt_root / 'EscapeFromTarkov_Data/Managed'
core = args.spt_root / 'BepInEx/core'
references = [args.netstandard, core / 'BepInEx.dll', core / '0Harmony.dll']
references += [managed / name for name in (
    'Assembly-CSharp.dll', 'Comfort.dll', 'UnityEngine.dll',
    'UnityEngine.CoreModule.dll', 'UnityEngine.InputLegacyModule.dll',
    'DissonanceVoip.dll', 'Sirenix.Serialization.dll', 'ItemComponent.Types.dll')]
for reference in references:
    if not reference.is_file():
        parser.error('Missing reference: ' + str(reference))
dll = output / 'ScopeWheelZoom.dll'
subprocess.run(['mcs', '-sdk:4.7.2', '-target:library', '-out:' + str(dll)]
               + ['-r:' + str(r) for r in references]
               + [str(source / 'Policy.cs'), str(source / 'Plugin.cs')], check=True)
print('Built: ' + str(dll))
if args.test:
    tests = output / 'Tests.exe'
    subprocess.run(['mcs', '-out:' + str(tests), '-r:' + str(dll),
                    str(source / 'Tests.cs')], check=True)
    env = dict(os.environ, MONO_PATH=str(output))
    subprocess.run(['mono', '--verify-all', str(tests)], env=env, check=True)
