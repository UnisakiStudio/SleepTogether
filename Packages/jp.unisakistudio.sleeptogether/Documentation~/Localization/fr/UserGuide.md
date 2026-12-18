# Sleep Together

2.0.0 · Non publié

Dans VRChat, deux amis peuvent s’allonger à vos côtés, un de chaque côté. Vos 9 poses et les 5 poses de chaque côté pour vos invités utilisent 13 animations. Vos invités peuvent vous rejoindre sans installer l’outil.

- [Page du produit sur BOOTH](https://yunisaki.booth.pm/items/3670993)
- [Historique des modifications](CHANGELOG.md)

## Mise à jour depuis une ancienne version

1. Sauvegardez tout le projet Unity et travaillez sur une copie.
2. Si vous avez ajouté l’outil directement dans l’ancienne fenêtre de configuration, retirez les anciens réglages de l’avatar et enregistrez la scène. Si vous avez utilisé le prefab d’intégration, laissez-le en place.
3. Si vous utilisez Kawaii Posing, mettez-le d’abord à jour vers la version 3.2.1 ou ultérieure avec ALCOM ou VCC.
4. Importez le programme d’installation comme indiqué ci-dessous. Dans « Migration depuis l’ancienne version », vérifiez le nom du produit et, le cas échéant, la destination des données de votre avatar. La migration s’arrête si des fichiers ajoutés ou modifiés sont détectés.
5. Avec votre accord, le programme met `UserGeneratedData` à l’abri dans `Assets/UniSakiStudio/SleepTogether_UserGeneratedData` si ce dossier existe. Il déplace ensuite l’ancien dossier `Assets/UniSakiStudio/SleepTogether` et son fichier `SleepTogether.meta` dans la Corbeille, puis ajoute la nouvelle version. Si vous annulez, les anciennes données restent intactes.

Le prefab d’intégration et son remplaçant partagent le même GUID. Des références peuvent être temporairement rompues. N’écrasez ni les scènes ni les prefabs tant que l’installation n’est pas terminée et que les emplacements et les références d’origine ne sont pas rétablis. Inutile d’ajouter à nouveau un prefab déjà en place.

## Installation

1. Décompressez le ZIP acheté et importez `添い寝ツール.unitypackage` dans Unity. Suivez les indications pour configurer la licence et les paquets.
2. Dans Hierarchy, faites un clic droit sur l’avatar. Dans “Unisaki Studio”, sélectionnez “Ajouter Sleep Together”. Prévisualisez les poses dans l’Inspector avant d’envoyer votre avatar.

Mettez à jour ce produit et Unisaki Posing System ensemble dans ALCOM ou VCC.

Unisaki Posing System `^3.3.4`

Environnement requis : Unity 2022.3, VRChat Avatars SDK 3.10.4 ou ultérieur, Modular Avatar 1.x à partir de 1.16.2 et NDMF 1.x à partir de 1.14.8. Mettez également à jour les dépendances nécessaires dans VCC ou ALCOM.

## Commandes de base dans le jeu

1. Dans Expressions, activez “Activer Sleep Together”. Dans “Réglages des poses”, choisissez votre position et votre pose, puis celle de votre ami dans “Invité à droite” ou “Invité à gauche”.
2. Ajustez les hauteurs pour aligner vos avatars, puis activez “Pieds fixes”.
3. Votre ami pointe l’espace libre à côté de vous, du côté choisi, et le sélectionne comme pour utiliser une chaise dans VRChat. Il s’allonge alors près de vous dans la pose que vous avez choisie.
4. Si son champ de vision tremble, demandez-lui de se relever avant de régler la hauteur.

**Activer Sleep Together** · **Ma hauteur de couchage** · **Hauteur de l’invité**

| Menu | Poses |
| --- | --- |
| Droite | [Droite] Sur la poitrine · [Droite] Chat en boule · [Droite] Câlin |
| Centre | [Centre] Sur le dos · [Centre] Repos royal · [Centre] Sur la poitrine |
| Gauche | [Gauche] Sur la poitrine · [Gauche] Chat en boule · [Gauche] Câlin |
| Invité à droite | [Invité à droite] Sur le dos · [Invité à droite] Repos royal · [Invité à droite] Sur la poitrine · [Invité à droite] Chat en boule · [Invité à droite] Câlin |
| Invité à gauche | [Invité à gauche] Sur le dos · [Invité à gauche] Repos royal · [Invité à gauche] Sur la poitrine · [Invité à gauche] Chat en boule · [Invité à gauche] Câlin |

Activez ou désactivez les verrouillages de la tête, des bras et des pieds pour choisir les parties du corps qui suivent vos mouvements. Avec « Pieds fixes », vous pouvez bouger la tête tout en conservant la pose du bas du corps. Pour inverser une pose ou régler sa hauteur, activez au préalable les fonctions correspondantes dans Unity.

## Où trouver les réglages

| Onglet | Réglages principaux |
| --- | --- |
| Fonctions | Ajouts au menu du jeu, Mode photo, respiration, icônes et vérification de la consommation de paramètres |
| Poses | Poses utilisées, recherche, ajout, réordonnancement, aperçu et ajustement de l’animation |
| Configuration de l'avatar | Corrections du corps, importation des poses d’origine ou de mouvements personnels et préréglages |

Activez les fonctions nécessaires avant d’envoyer l’avatar. Les éléments dotés de « Ouvrir les réglages » peuvent afficher des réglages détaillés juste en dessous.

## Langue d’affichage et documentation hors ligne

Choisissez la langue d’affichage dans « Language / 言語 », tout en haut de l’Inspector. Ce choix s’applique à la fois à l’Inspector et aux menus VRChat générés. Renvoyez l’avatar pour modifier l’affichage dans le jeu.

Sans choix explicite, la langue de l’ordinateur est utilisée ; une langue non prise en charge est remplacée par l’anglais. Windows, macOS et Linux sont pris en charge. La dernière langue choisie est enregistrée dans EditorPrefs et réutilisée dans les autres projets du même utilisateur du système sur cet ordinateur. Tous les outils de poses et avatars utilisent la même langue. La modifier dans l’Inspector de n’importe quel outil met à jour le réglage commun ; les choix de langue propres aux avatars sont ignorés. Ce réglage n’est pas synchronisé avec d’autres ordinateurs. Le stockage de la licence reste inchangé. Le bouton de langue apparaît uniquement lors de la première confirmation d’installation si aucune langue n’est enregistrée. Les changements ultérieurs se font dans l’Inspector.

[🌐](../index.html)

## Vérification et ajustement des poses

« Aperçu » sur chaque entrée de « Poses » affiche la posture dans la Scene. Ouvrez « Ajustement de l'animation » pour régler l’orientation du corps et les articulations tout en regardant l’aperçu, puis enregistrez le résultat.

La recherche par nom de pose, l’ajout de plusieurs animations et le changement d’ordre s’effectuent également dans « Poses ». Désactivez ou supprimez les poses inutiles.

L’aperçu simple n’exécute pas le build MA ou NDMF : vérifiez aussi l’état final, tenues et autres systèmes compris, après le build de l’avatar.

### Ajustement à la morphologie

L’ajustement automatique des membres fourni est disponible, mais toutes les poses n’ont pas besoin d’IK. Dans la fenêtre d’ajustement de l’animation, « Activer l'ajustement automatique des membres » agit globalement et « Activer l'IK pour cette pose » agit individuellement.

« Intégrer l'IK aux ajustements » enregistre le résultat automatique actuel dans une nouvelle animation d’ajustement et désactive l’IK de la pose concernée. Vous pouvez ensuite terminer à la main. Ce bouton nécessite l’ajustement automatique global et de la pose actifs, avec des réglages IK applicables.

### Icônes des poses

Activez « Générer les icônes des poses » dans « Fonctions » pour ajouter des images des poses au menu du jeu. La génération des images allonge d’autant le temps de build. Pour limiter leur taille, activez « Réduire la taille des icônes ». Les icônes de poses ne sont pas générées pour Android.

### Hauteur pieds et Hauteur sol

Activez les éléments voulus dans « Fonctions > Fonctions du menu » dans Unity : ils sont ajoutés au menu « Réglages » de VRChat.

- **Hauteur pieds** : règle la hauteur du côté des pieds tout en conservant la position de la tête. Utilisez cette option lorsque les pieds s’enfoncent dans le sol ou flottent au-dessus, ou pour vous mettre à la hauteur de votre partenaire.
- **Hauteur sol** : déplace tout le corps verticalement, tête comprise. 50% correspond à la hauteur d’origine, 0% à 3m plus bas et 100% à 3m plus haut. Pour revenir à la hauteur d’origine, ramenez la valeur aux alentours de 50%.

### Mode photo

Vous pouvez déplacer votre avatar à un endroit où vous le voyez, régler sa direction et prendre des photos.

1. Dans Unity, activez « Fonctions > Fonctions du menu > Mode photo ».
2. Dans VRChat, ouvrez « Mode photo », puis choisissez la pose voulue dans « Choisir pose ».
3. « Distance » déplace l’avatar jusqu’à 3m vers l’avant. Lorsque la distance est supérieure à 0, l’avatar vous fait face.
4. Faites-le pivoter avec « Direction » puis, une fois la position trouvée, activez « Pieds fixes » si nécessaire. Les pieds ne sont pas verrouillés automatiquement au démarrage : vous pouvez ajuster la position avant de les fixer.
5. Une fois les photos terminées, appuyez sur « Quitter photo ». La distance et la direction sont réinitialisées et les pieds sont déverrouillés.

Si « Sans gestes » a été ajouté au menu, vous pouvez aussi changer les gestes des mains en Mode photo.

Si vous ne modifiez la position et la direction que dans votre propre vue, le Mode photo n’utilise aucun paramètre synchronisé. Pour montrer la même position et la même direction aux autres personnes, activez « Fonctions > Fonctions pratiques > Synchroniser le Mode photo » dans Unity.

Si votre propre tête disparaît lorsqu’elle s’approche et gêne la prise de photos, activez « Garder la tête visible en Mode photo ». Cette option s’applique à votre propre vue pendant les photos ; l’affichage habituel revient à la sortie du mode.

### Miroir et Sans gestes

- **Miroir** : activez « Fonctions > Fonctions du menu > Miroir », puis inversez la gauche et la droite de la pose depuis le menu de VRChat.
- **Sans gestes** : activez « Fonctions > Fonctions du menu > Sans gestes ». Une fois l’option activée dans VRChat, la forme des doigts définie dans la pose est conservée même lorsque vous serrez les manettes.

### Réduire les déformations liées à la rotation de la tête

Activez « Fonctions > Fonctions pratiques > Réduire les déformations liées à la rotation de la tête ». Utilisez cette option lorsque, une fois « Tête fixe » désactivé, le corps se déforme parce que l’orientation de la tête diffère de celle de la pose d’origine.

## Précalcul

« Actualiser le précalcul » enregistre les menus et les animations générés afin de les réutiliser lors du build de l’avatar et de l’accélérer. Sans précalcul, le build ordinaire génère lui-même les données nécessaires.

Après avoir modifié des poses ou des fonctions, consultez « Vérifier les réglages » dans l’Inspector et, si vous utilisez le précalcul, actualisez-le. Masquer un avertissement ne met pas à jour les données générées.

## Précautions d’utilisation

- Le verrouillage de pose avec suivi du corps entier n’est pas pris en charge.
- La morphologie, les vêtements et les modifications de l’avatar peuvent nécessiter des ajustements supplémentaires.
- L’intégration peut être incorrecte avec des couches Base particulières ou d’autres systèmes de posture. Si les verrouillages fonctionnent mal, vérifiez aussi « Configuration de l'avatar > Intégrer les verrouillages de suivi aux autres outils ».
- Les corrections de déplacement et rotation du Mode photo et de hauteur du sol s’appliquent aussi aux mouvements standards ou personnels sans pose sélectionnée. Vérifiez dans le client VRChat le point de vue et le comportement après remplacement des mouvements standards.
- « Désactiver le balancement au repos de VRChat » agit sur l’attente standard. Cette fonction n’arrête pas les mouvements provenant de toutes les autres sources.

Pour signaler un problème, fournissez les versions de ce produit et de Unisaki Posing System, celles de Unity, VRChat SDK, Modular Avatar et NDMF, l’avatar utilisé, les étapes de reproduction et les erreurs de la Console.

[https://help.unisakistudio.jp/](https://help.unisakistudio.jp/)

## Conditions d’utilisation

N’utilisez ce produit qu’après avoir accepté ses conditions d’utilisation, rédigées avec la licence VN3.

- [日本語 · PDF](../../../Documents/%E6%B7%BB%E3%81%84%E5%AF%9D%E3%83%84%E3%83%BC%E3%83%AB%E5%88%A9%E7%94%A8%E8%A6%8F%E7%B4%84%EF%BC%88%E6%97%A5%E6%9C%AC%E8%AA%9E%E7%89%88%EF%BC%89.pdf)
- [English · PDF](../../../Documents/SleepTogetherTermsOfUse%28English%29.pdf)
