#!/bin/bash
# Compile BelowTheCity outside Unity with the real Roslyn compiler (C# 9, like Unity 6) against hand-written
# API stubs, in the same assembly split as the .asmdef files, then run the EditMode tests with NUnit.
# Requirements (Ubuntu): dotnet-sdk-8.0, mono-complete (or mono-runtime + mono reference assemblies), nunit-console, libnunit-cil-dev
# Usage: tools/compilecheck/build.sh [runtime]      (run from the repository root)
set -u
HERE="$(cd "$(dirname "$0")" && pwd)"; ROOT="$(cd "$HERE/../.." && pwd)"
SRC="$ROOT/Assets/_BelowTheCity"; OUT="${OUT:-$HERE/out}"; mkdir -p "$OUT"
SDK=$(ls -d /usr/lib/dotnet/sdk/*/ | tail -1)
CSC="dotnet ${SDK}Roslyn/bincore/csc.dll -nologo -langversion:9 -nostdlib -noconfig -nowarn:CS0649,CS0414,CS0169,CS0067,CS8632 -debug-"
M=/usr/lib/mono/4.5
BASE="-r:$M/mscorlib.dll -r:$M/System.dll -r:$M/System.Core.dll -r:$M/Microsoft.CSharp.dll -r:$M/System.Xml.dll"
run() { local name=$1; shift; "$@" > "$OUT/$name.log" 2>&1; local rc=$?; echo "$name: rc=$rc errors=$(grep -c 'error CS' "$OUT/$name.log")"; return $rc; }
run Engine $CSC -langversion:latest $BASE -t:library -out:"$OUT/UnityEngine.dll" -recurse:"$HERE/stubs/Engine/*.cs" || exit 1
run EditorStubs $CSC -langversion:latest $BASE -r:"$OUT/UnityEngine.dll" -t:library -out:"$OUT/UnityEditor.dll" -recurse:"$HERE/stubs/Editor/*.cs" || exit 1
run Runtime $CSC $BASE -r:"$OUT/UnityEngine.dll" -t:library -out:"$OUT/BelowTheCity.Runtime.dll" -recurse:"$SRC/Scripts/*.cs" || exit 1
run RuntimeInEditor $CSC $BASE -define:UNITY_EDITOR\;DEVELOPMENT_BUILD -r:"$OUT/UnityEngine.dll" -r:"$OUT/UnityEditor.dll" -t:library -out:"$OUT/tmp_rt_editor.dll" -recurse:"$SRC/Scripts/*.cs" || exit 1
[ "${1:-}" = runtime ] && exit 0
run Editor $CSC $BASE -define:UNITY_EDITOR -r:"$OUT/UnityEngine.dll" -r:"$OUT/UnityEditor.dll" -r:"$OUT/BelowTheCity.Runtime.dll" -t:library -out:"$OUT/BelowTheCity.Editor.dll" -recurse:"$SRC/Editor/*.cs" || exit 1
run Tests $CSC $BASE -define:UNITY_EDITOR\;UNITY_INCLUDE_TESTS -r:"$OUT/UnityEngine.dll" -r:"$OUT/BelowTheCity.Runtime.dll" -r:/usr/lib/cli/nunit.framework-2.6.3/nunit.framework.dll -t:library -out:"$OUT/BelowTheCity.Tests.dll" -recurse:"$SRC/Tests/*.cs" || exit 1
cp /usr/lib/cli/nunit.framework-2.6.3/nunit.framework.dll "$OUT/" 2>/dev/null
(cd "$OUT" && nunit-console BelowTheCity.Tests.dll -nologo -xml=TestResult.xml | grep -E "Tests run|Failures:|^[0-9]+\)")
