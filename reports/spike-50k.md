# Rapport — Spike test 50k

**Test exécuté** : `task spike-50k` (spike test, 50 000 films)

## 1. Capture Grafana

_Collez ici une capture d’écran du dashboard Grafana (http://localhost:3000/d/k6-load-testing/k6-load-testing) pendant ou après l’exécution du test._

<!-- Remplacer par votre capture, ex. : ![Capture spike-50k](captures/spike-50k.png) -->

![Capture spike-50k](
captures/spike50k.png)

## 2. Observations

_Décrivez ce que vous constatez lors de l’exécution du test (pic de charge, latence, erreurs, dégradation, reprise, etc.)._

- **Débit** : 3 000 requêtes totales, ~28,7 req/s en moyenne, pic à ~51 req/s.
- **Latence** : mean 2,57 s, med 2,40 s, p90 5,83 s, p95 6,60 s, p99 7,82 s, max 9,85 s.
- **Erreurs** : aucune (No data).
- **Thresholds** : p95 > 5 s (6,60 s) → **non respecté** (exit code 99).
