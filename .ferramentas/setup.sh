#!/usr/bin/env bash
# Prepara este clone para trabalhar no projeto. Pode rodar quantas vezes quiser.
# Windows: rode no Git Bash (vem com o Git for Windows).
#
# Faz:
#  - confere o Git LFS e liga os filtros dele na máquina (git lfs install --skip-repo)
#  - core.hooksPath = .githooks  (commit-msg, pre-commit com Gitleaks e os hooks do Git LFS)
#  - UnityYAMLMerge como `git mergetool` deste clone, para cenas e prefabs,
#    se o projeto Unity já existir e a versão dele estiver instalada pelo Unity Hub.
#    Caminho fora do padrão: UNITY_YAML_MERGE=/caminho/do/UnityYAMLMerge bash .ferramentas/setup.sh
#  - avisa se o Gitleaks não estiver instalado
set -euo pipefail

raiz="$(cd "$(dirname "$0")/.." && pwd)"
cd "$raiz"

command -v git >/dev/null || { echo "ERRO: precisa do git instalado."; exit 1; }
git rev-parse --git-dir >/dev/null 2>&1 || { echo "ERRO: rode dentro do clone do repositório."; exit 1; }

if ! git lfs version >/dev/null 2>&1; then
  echo "ERRO: Git LFS não está instalado. Instale (https://git-lfs.com) e rode este script de novo."
  exit 1
fi
git lfs install --skip-repo >/dev/null
chmod +x .githooks/*
git config core.hooksPath .githooks
echo "ok: Git LFS ligado; hooks em .githooks"

versao_arq="game/ProjectSettings/ProjectVersion.txt"
if [ -f "$versao_arq" ]; then
  versao="$(sed -n 's/^m_EditorVersion: //p' "$versao_arq" | tr -d '\r')"
  merge="${UNITY_YAML_MERGE:-}"
  if [ -z "$merge" ]; then
    for candidato in \
      "/c/Program Files/Unity/Hub/Editor/$versao/Editor/Data/Tools/UnityYAMLMerge.exe" \
      "/Applications/Unity/Hub/Editor/$versao/Unity.app/Contents/Tools/UnityYAMLMerge" \
      "$HOME/Unity/Hub/Editor/$versao/Editor/Data/Tools/UnityYAMLMerge"; do
      if [ -f "$candidato" ]; then merge="$candidato"; break; fi
    done
  fi
  if [ -n "$merge" ] && [ -f "$merge" ]; then
    git config merge.tool unityyamlmerge
    git config mergetool.unityyamlmerge.trustExitCode false
    git config mergetool.unityyamlmerge.cmd "'$merge' merge -p \"\$BASE\" \"\$REMOTE\" \"\$LOCAL\" \"\$MERGED\""
    echo "ok: UnityYAMLMerge configurado ($merge)"
  else
    echo "AVISO: UnityYAMLMerge do Unity $versao não encontrado. Instale essa versão pelo Unity Hub ou informe o caminho em UNITY_YAML_MERGE."
  fi
else
  echo "AVISO: o projeto Unity ainda não foi criado ($versao_arq não existe). Rode de novo depois de criá-lo para configurar o UnityYAMLMerge."
fi

command -v gitleaks >/dev/null 2>&1 \
  || echo "AVISO: gitleaks não instalado; commits sem varredura de segredos (https://github.com/gitleaks/gitleaks)."
