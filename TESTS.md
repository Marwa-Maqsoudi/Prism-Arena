# Points de test · Prism Arena

| # | Point de test | Comment vérifié | Résultat |
|---|---|---|---|
| 1 | Un projectile rapide ne traverse jamais une cible fine | `Projectile Speed` augmenté, essai avec Discrete puis Continuous Dynamic sur le prefab `EnergyOrb` | ✅ OK en Continuous Dynamic |
| 2 | Après deux minutes de tir, le nombre d'objets dans la Hierarchy reste stable | Tir continu en mode orbe, observation des orbes sous `Gun` (`ProjectilePool`) | ✅ OK, le pool réutilise les orbes |
| 3 | Une cible blindée demande exactement 2 impacts, chaque type donne ses points | Un tir : effet de choc seulement, deuxième tir : +200. Fixe +100, mobile +150 | ✅ OK |
| 4 | Avec 0 tir, la précision affiche 0 %, sans erreur ni NaN | Manche sans cliquer | ✅ OK (0 %, aucune erreur dans la Console) |
| 5 | La manche s'arrête à 60 s, le générateur aussi | Manche complète, plus aucune cible après 00:00 | ✅ OK |
| 6 | Le meilleur score survit à la sortie du mode Play et n'est remplacé que par un score plus haut | Manche, arrêt de Play, nouvelle manche plus basse puis plus haute | ✅ OK (`PlayerPrefs`) |
| 7 | Un projectile qui rate revient au pool après 3 s | Tir dans le vide, l'orbe disparaît de la scène après environ 3 s | ✅ OK |

Remarque : à relire et à ajuster avant l'envoi si un point se comporte autrement sur ta machine.
