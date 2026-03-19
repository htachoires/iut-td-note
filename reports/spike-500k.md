# Rapport — Spike test 500k

**Test exécuté** : `task spike-500k` (spike test, 500 000 films)

## 1. Capture Grafana

_Collez ici une capture d’écran du dashboard Grafana (http://localhost:3000/d/k6-load-testing/k6-load-testing) pendant ou après l’exécution du test._

<!-- Remplacer par votre capture, ex. : ![Capture spike-500k](captures/spike-500k.png) -->

![Capture spike-500k](captures/spike500k.png)

## 2. Observations

_Décrivez ce que vous constatez lors de l’exécution du test (pic de charge, latence, erreurs, dégradation, reprise, etc.)._

- **Débit** : 1 670 requêtes totales, ~15,7 req/s en moyenne, pic à ~35 req/s.
- **Latence** : mean 5,06 s, med 5,34 s, p90 9,12 s, p95 9,68 s, p99 10,6 s, max 11,8 s.
- **Erreurs** : aucune (No data).
- **Thresholds** : p95 > 5 s (9,68 s) → **non respecté** (exit code 99).
