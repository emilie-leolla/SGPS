# Fiche de tests — SGPS

Les tests se font avec les données de démonstration chargées au démarrage (`dotnet run`). Cocher la dernière colonne après chaque test.

| N° | Menu | Ce qu'on fait | Résultat attendu | OK ? |
| --- | --- | --- | --- | --- |
| 1 | Menu principal | Taper `abc` | « Veuillez entrer un nombre. » puis la question revient | |
| 2 | Menu principal | Taper `9` | « Choix invalide. » | |
| 3 | 1. Élèves → Afficher | Afficher la liste | 10 élèves alignés en colonnes | |
| 4 | 1. Élèves → Ajouter | Ajouter un élève avec le matricule `E001` | Refusé : « Le matricule E001 est déjà utilisé. » | |
| 5 | 1. Élèves → Ajouter | Ajouter un élève avec un nom vide | Refusé : « Le nom est obligatoire. » | |
| 6 | 1. Élèves → Rechercher | Taper `mar` | Trouve NGO Marie | |
| 7 | 1. Élèves → Rechercher | Taper `Tle C` | Trouve les 4 élèves de Tle C | |
| 8 | 1. Élèves → Modifier | Modifier la classe d'un élève | « Élève modifié. » et la nouvelle classe s'affiche | |
| 9 | 2. Enseignants → Supprimer | Supprimer l'enseignant n° 1 | Refusé : il donne encore une matière | |
| 10 | 3. Matières → Ajouter | Coefficient `15` | Refusé : « Le coefficient doit être compris entre 1 et 10. » | |
| 11 | 3. Matières → Ajouter | Enseignant n° `99` | Refusé : « Aucun enseignant avec le numéro 99. » | |
| 12 | 4. Notes → Ajouter | Note `25` | Refusé : « La note doit être comprise entre 0 et 20. » | |
| 13 | 4. Notes → Ajouter | Note `-3` | Refusé | |
| 14 | 4. Notes → Ajouter | Note `14,5` | Acceptée (la virgule fonctionne) | |
| 15 | 4. Notes → Rechercher | Taper `NGO` | Affiche les 5 notes de NGO Marie | |
| 16 | 5. Taux de réussite | — | 90,00 % (9 élèves sur 10 ont au moins 10/20) | |
| 17 | 6. Moyennes → Élève | Matricule `E001` | 17,36 /20 | |
| 18 | 6. Moyennes → Classe | `Tle C` | 14,66 /20 | |
| 19 | 6. Moyennes → Matière | `Anglais` | 16,00 /20 | |
| 20 | 6. Moyennes → Âge | `2nde A` | 15,33 ans | |
| 21 | 7. Primes | — | TCHAMBA Eric (Anglais), 16,00 | |
| 22 | 8. Bourses | — | 4 élèves, du meilleur au moins bon : NGO, MBALLA, FOUDA, ATANGANA | |
| 23 | 1. Élèves → Supprimer | Supprimer l'élève n° 4 | « Élève et ses notes supprimés. » ; le taux de réussite passe à 100,00 % | |
| 24 | 0. Quitter | Taper `0` | L'application se ferme | |