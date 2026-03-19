# Rapport — Load test 50k

**Test exécuté** : `task load-50k` (load test, 50 000 films)

## 1. Capture Grafana

_Collez ici une capture d’écran du dashboard Grafana (http://localhost:3000/d/k6-load-testing/k6-load-testing) pendant ou après l’exécution du test._

<!-- Remplacer par votre capture, ex. : ![Capture load-50k](captures/sample.png) -->

![Capture load-50k](captures/load50k.png)

## 2. Observations

_Décrivez ce que vous constatez lors de l’exécution du test (débit, latence, erreurs, comportement du système, etc.)._

- **Débit** : 3 020 requêtes totales, ~25,4 req/s en moyenne, pic à ~48 req/s.
- **Latence** : mean 504 ms, med 364 ms, p90 1,14 s, p95 1,39 s, p99 1,79 s, max 2,44 s.
- **Erreurs** : aucune (No data).
- **Thresholds** : tous respectés (p95 < 2 s, p99 < 4 s, taux d'erreur < 1 %).
