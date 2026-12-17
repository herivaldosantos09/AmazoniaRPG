# Estado do projeto

- Data: 2026-12-18
- Status: em desenvolvimento (Bloco 1)
- Plataforma: Unity 6.3 LTS + URP (C#)
- Projeto Unity: AmazoniaRPGUnity
- Objetivo Bloco 1: primeira batalha 3D jogavel visivel (4 herois x 4 inimigos, turnos, ataque, vida, vitoria/derrota)
- Cena prototipo: Assets/Scenes/BattlePrototype.unity (bootstrap cria arena/UI/unidades em runtime; 3 cenarios: Clareira da Feira das Aguas / Trapiche do Rio / Tenda de Mercado)
- Assets gratis: RPG Tiny Hero Duo PBR Polyart + Low-Poly Simple Nature Pack (importados). Codigo atualizado para usar prefabs (Male/FemaleCharacterPBR) e props do SimpleNaturePack quando disponiveis no Editor; fallback para primitivas. Ajuste de altura (roots y=0) aplicado.
- Checagem tecnica (2026-12-18): Unity 6000.3.30f1 batchmode executado para compilar; apos correção (asmdef + com.unity.ugui) nao apareceram erros CS no log, mas o processo saiu com codigo 1 (inconclusivo). **Pendente teste Play real no Editor.**
- Tripo AI (logado ontem): 5 modelos visiveis (sem download): ef1ef80e guerreira T-pose quad 5666 faces (H1 candidata); 8f3e31f0 xama caveira/chifres A-pose; 925fb288 anao voxel (estilo isolado, arriscado p/ rig humanoide); d74b4ad8 orc verde machado; 888cad9d guerreiro bronze/chifres A-pose. Recomendacao: manter mesmo estilo da guerreira (sem misturar voxel/realista/stylized no time principal).
- Repositorio GitHub: https://github.com/herivaldosantos09/AmazoniaRPG (remote configurado; push master ate cd81c09/atual). Pagina mostrou selo Public - confirmar/tornar Private em Settings > Change visibility.
- Regra permanente: preservar o que funciona, corrigir o que quebra, documentar o que foi aprendido, testar cada alteracao (regressao), evoluir a cada versao.
- Autorizacao: diretora (Erivaldo) autorizou proximos passos (2026-12-17).
