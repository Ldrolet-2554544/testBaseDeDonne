
## Symboles de cardinalités (en Crow's Foot)

| Symbole | Signification | Cardinalité |
|---------|---------------|-------------|
| `\|`     | Exactement un, obligatoire | 1  |
| `o`     | Zéro (optionnel, nullable) | 0 |
| `{`     | Plusieurs | N |
| `o\|`    | Zéro ou un | 0..1 |
| `\|{`    | Un ou plusieurs | 1..N |
| `o{`    | Zéro ou plusieurs | 0..N |

## Résumé des types de relations

- **1:1** -> `||--||` : exactement un (obligatoires) des deux côtés.
- **1:N** -> `||--o{` : un (obligatoire) d'un côté, zéro (optionnel) ou plusieurs de l'autre.
- **N:M** -> `}|--|{` : plusieurs des deux côtés.

## Schéma entité-relation complet (avec propriétés)
```mermaid
erDiagram
    CLIENT |o--o{ GATEAU: "achète (relation 1:N)"

    CLIENT {
        int Id PK
        string Prenom
        string Nom
        bool EstClientRegulier
        DateOnly DateCreation
        TypeGateau GateauPreferee
    }
    GATEAU {
        int Id PK
        DateOnly MeilleureAvant
        decimal Prix
    }

```
## **Règles de passage du modèle Entité-Relation au modèle Relationnel**

| Type de Relation | Action |
|------------------|--------|
| **1:1** | Clé étrangère dans une des deux tables (ou les deux) |
| **1:N** | Clé étrangère dans la table du côté N |
| **N:M** | Créer une table de jonction avec les deux clés étrangères comme clé composite |
| **Attributs de relation sur N:M** | Ajouter les attributs dans la table de jonction |

# Explication des relations du diagramme ER
## **CLIENT - GATEAU (Relation 1:N optionnelle)**
Un client peut acheter **plusieurs** gâteaux (ou aucun), et un gâteau peut être acheté par **un seul** client (ou par aucun s'il n'est pas encore vendu).

**Passage au modèle relationnel : ** La clé étrangère `ClientId` est **nullable** dans GATEAU (un gâteau peut ne pas avoir de client).

```
CLIENT(Id, Prenom, Nom, EstClientRegulier, DateCreation, GateauPreferee)
GATEAU(Id, MeilleureAvant, Prix, ClientId)
```

**En base de données : ** La table GATEAU contient une clé étrangère **nullable** `ClientId?` qui pointe vers CLIENT. Le `?` (nullable) indique que cette relation est optionnelle.
## Schéma relationnel complet
```
CLIENT(Id PK, Prenom, Nom, EstClientRegulier, DateCreation, GateauPreferee)
GATEAU(Id PK, MeilleureAvant, Prix, ClientId FK nullable)
```

**Remarque : ** Dans une table pivot (relation N:M), les clés étrangères qui forment la clé primaire composée sont toujours NOT NULL.

Une clé primaire ne peut jamais être NULL (règle fondamentale des bases de données)
GateauId et IngredientId forment ensemble la clé primaire : PK(GateauId, IngredientId)
Donc les deux sont obligatoirement NOT NULL


```mermaid

erDiagram
   
   CLIENT {
        int Id PK
        string Prenom
        string Nom
        bool EstClientRegulier
        DateOnly DateCreation
        TypeGateau GateauPreferee
    }
```
```mermaid
erDiagram
    GATEAU {
        int Id PK
        DateOnly MeilleureAvant
        decimal Prix
        int ClientId FK "nullable"
    }
    
```

## Passage en C# : Diagramme de classes simplifié

```mermaid
classDiagram
  
    class Client {
        +int Id
        +string Prenom
        +string Nom
        +bool EstClientRegulier
        +DateOnly DateCreation
        +TypeGateau GateauPreferee
        +List~Gateau~ Gateaux
    }
    
    class Gateau {
        +int Id
        +DateOnly MeilleureAvant
        +decimal Prix
        +int? ClientId
        +Client? Client
    }
        
    Client "0..1" --> "0..*" Gateau : achète

```