# Rapport — Load test 500k

**Test exécuté** : `task load-500k` (load test, 500 000 films)

## 1. Capture Grafana

_Collez ici une capture d’écran du dashboard Grafana (http://localhost:3000/d/k6-load-testing/k6-load-testing) pendant ou après l’exécution du test._

<!-- Remplacer par votre capture, ex. : ![Capture load-500k](captures/load-500k.png) -->

![Capture load-500k](captures/load500k.png)

## 2. Observations

_Décrivez ce que vous constatez lors de l’exécution du test (débit, latence, erreurs, comportement du système, etc.)._

- **Débit** : 1 830 requêtes totales, ~15,1 req/s en moyenne, pic à ~33 req/s.
- **Latence** : mean 1,49 s, med 1,59 s, p90 2,37 s, p95 2,57 s, p99 2,96 s, max 3,53 s.
- **Erreurs** : aucune (No data).
- **Thresholds** : p95 > 2 s (2,57 s) → **non respecté** (exit code 99).
