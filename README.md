# 🐱 DesktopCat

> Un compagnon virtuel de bureau interactif, autonome et multilingue (Desktop Pet).

[![Version](https://img.shields.io/badge/version-1.0.0-blue.svg)]()
[![Platform](https://img.shields.io/badge/platform-Windows%20%7C%20macOS%20%7C%20Linux-lightgrey.svg)]()
[![Status](https://img.shields.io/badge/status-Stable-success.svg)]()

## 📝 Présentation

**DesktopCat** est une application de bureau légère qui génère une surcouche transparente (overlay) sur laquelle évolue un compagnon virtuel. Conçu pour fonctionner en arrière-plan sans perturber le flux de travail de l'utilisateur, ce programme intègre des mécaniques de type *Tamagotchi* (gestion d'état et de statistiques) et un moteur d'interaction basé sur les événements de la souris.

## ✨ Fonctionnalités Principales

- **Rendu en Superposition (Overlay) :** L'application s'exécute au-dessus des autres fenêtres système avec un fond transparent, permettant une utilisation ininterrompue de l'ordinateur.
- **Interactions Physiques (Drag & Drop) :** L'entité virtuelle est déplaçable librement sur l'écran (clic gauche). Cette interaction mécanique est couplée au moteur de statistiques (augmente la jauge d'affection).
- **Interface Contextuelle :** Un clic droit sur l'entité ouvre un menu de contrôle permettant de gérer les états de l'application et de déclencher des routines spécifiques.
- **Tracking de Curseur (Module "Jeu du Laser") :** Un mode interactif qui modifie l'algorithme de pathfinding de l'entité pour suivre dynamiquement et tenter d'intercepter les coordonnées `(X, Y)` du curseur de l'utilisateur, avec un boost de vitesse.
- **Mode Focus (Ne pas déranger) :** Routage automatique vers une zone de repos (ancrage dans le coin inférieur droit de l'écran) pour suspendre les animations de déplacement, libérer l'espace visuel et accélérer la régénération d'énergie.

---

## 📊 Gestion des États (Statistiques)

Le cœur de l'application repose sur la gestion de quatre variables d'état (besoins) qui évoluent de manière temporelle (décrémentation passive) et réagissent aux inputs de l'utilisateur. Ces jauges peuvent être monitorées via l'option **"Afficher les besoins"**.

| Statistique | Comportement & Conséquences | Action Corrective |
| :--- | :--- | :--- |
| **🍗 Faim** | Décroît passivement avec le temps. | Déclencher l'action `Donner à manger` (Feedback: "Miam!"). |
| **💧 Soif** | Décroît passivement avec le temps. | Déclencher l'action `Donner à boire` (Feedback: "Slurp!"). |
| **❤️ Amour** | Influence le comportement global. Augmente lors des interactions. | `Caresser`, déplacer l'entité, ou jouer au "Jeu de la souris". (Feedback: Génération de particules/cœurs et ronronnement). |
| **⚡ Énergie** | Se consomme lors des déplacements et des jeux. Si la valeur atteint `0`, une routine de sommeil automatique est déclenchée. | S'endort automatiquement ou forcer le `Mode Ne pas déranger`. |

---

## 🎮 Contrôles et Inputs

L'ergonomie de l'application est pensée pour être pilotée uniquement à la souris :

*   **Clic Gauche (Maintenu) :** `Drag & Drop` pour déplacer le chat. Modifie l'état (Amour++).
*   **Clic Droit :** Ouvre le **Menu Contextuel** avec accès aux fonctions suivantes :
    *   Affichage/Masquage des HUD de statistiques.
    *   Déclenchement des événements vitaux (`Manger`, `Boire`, `Caresser`).
    *   Toggle du mode jeu (`Jeu de la souris`).
    *   Toggle du mode focus (`Ne pas déranger / Panier`).
    *   Paramètres de configuration (Langues).

---

## 🌍 Internationalisation (i18n)

DesktopCat intègre un module multilingue robuste, conçu pour supporter différents encodages et sens de lecture, sélectionnables à la volée depuis le menu contextuel :

*   🇫🇷 **Français** (Langue par défaut)
*   🇬🇧 **Anglais**
*   ⵣ **Tamazight** (Support complet du rendu des caractères **Tifinagh**)
*   🇸🇦 **Arabe** (Support du rendu de droite à gauche - RTL)

