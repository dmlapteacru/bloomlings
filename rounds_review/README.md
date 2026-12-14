# Раунды: обзор (12.12.2026)

Источник: ветка `ccr-88654863-q3lf9f` (самая свежая; `main` устарел и содержит только старые 94 уровня).

- `levels-1-200/` — все 200 раундов игры в кубиках (лист от 14.11.2026, контент v9; уровни с тех пор не менялись):
  `all-1-200.jpg` — все на одном полотне, `L001-L050.jpg` … `L151-L200.jpg` — по волнам, `README.md` — таблица уровней.
- `free-pictures/` — одобренные картинки пула, которые ещё не стоят ни в одном раунде (565 из 762; в раундах 197 из
  пула + 3 закреплённые за L1–L3): `free-all.jpg` — все разом, `free-1…5-*.jpg` — по 120 с названиями, клетками и
  цветами, `free.tsv` — список. Пересобрать:
  `python3 rounds_review/free-pictures/render_free_sheets.py <content/rounds/approved> rounds_review/free-pictures`.
- `other-pictures/` — картинки манифеста `content/rounds/pictures/` вне одобренных: `drafts.jpg` (21 черновик, ждут
  решения) и `rejected.jpg` (35 отклонённых), с таблицами `.tsv`. Нарисованы из матриц палитрой раундов. Пересобрать:
  `python3 rounds_review/other-pictures/render_other_sheets.py <content/rounds/pictures> rounds_review/other-pictures`.

Всего в манифесте 821 картинка: 200 в раундах, 565 одобрены и свободны, 21 черновик, 35 отклонены.
