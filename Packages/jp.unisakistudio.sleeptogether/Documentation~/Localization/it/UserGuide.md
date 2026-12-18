# Sleep Together

2.0.0 · Non ancora pubblicata

In VRChat, fino a due amici possono sdraiarsi accanto a te, uno per lato. Le tue 9 pose e le 5 per lato degli ospiti condividono 13 animazioni. Gli ospiti possono partecipare senza installare lo strumento.

- [Pagina del prodotto su BOOTH](https://yunisaki.booth.pm/items/3670993)
- [Cronologia delle modifiche](CHANGELOG.md)

## Aggiornare da una versione precedente

1. Esegui il backup dell’intero progetto Unity e lavora su una copia.
2. Se hai aggiunto lo strumento direttamente dalla vecchia finestra di configurazione, rimuovi le vecchie impostazioni dall’avatar e salva la scena. Se hai usato il prefab di integrazione, lascialo al suo posto.
3. Se usi Kawaii Posing, aggiornalo prima alla versione 3.2.1 o successiva con ALCOM o VCC.
4. Importa il programma di installazione come indicato sotto. In “Migrazione dalla versione precedente” verifica il nome del prodotto e, se sono presenti dati dell’avatar, la loro destinazione. Se vengono rilevati file aggiunti o modificati, la migrazione si interrompe.
5. Solo con il tuo consenso il programma sposta `UserGeneratedData`, se presente, in `Assets/UniSakiStudio/SleepTogether_UserGeneratedData` per proteggerne i dati. Poi sposta la vecchia cartella `Assets/UniSakiStudio/SleepTogether` e il file `SleepTogether.meta` nel Cestino e aggiunge la nuova versione. Se annulli, i vecchi dati restano intatti.

Il prefab di integrazione e quello nuovo hanno lo stesso GUID. Durante la migrazione alcuni riferimenti potrebbero interrompersi temporaneamente. Non sovrascrivere scene o prefab finché l’installazione non sarà terminata e le posizioni e i riferimenti originali non saranno ripristinati. Non aggiungere di nuovo un prefab già presente.

## Installazione

1. Estrai lo ZIP acquistato e importa `添い寝ツール.unitypackage` in Unity. Segui le istruzioni per configurare la licenza e i pacchetti.
2. Fai clic destro sull’avatar nella Hierarchy. In “Unisaki Studio” seleziona “Aggiungi Sleep Together”. Visualizza l’anteprima delle pose nell’Inspector prima di caricare l’avatar.

Aggiorna insieme il prodotto e Unisaki Posing System in ALCOM o VCC.

Unisaki Posing System `^3.3.4`

Requisiti: Unity 2022.3, VRChat Avatars SDK 3.10.4 o successivo, Modular Avatar 1.x dalla versione 1.16.2 e NDMF 1.x dalla versione 1.14.8. Aggiorna insieme i pacchetti necessari con VCC o ALCOM.

## Comandi di base nel gioco

1. In Expressions attiva “Attiva Sleep Together”. In “Impostazioni pose” scegli la tua posizione e la tua posa, poi scegli quella del tuo amico in “Ospite a destra” o “Ospite a sinistra”.
2. Regola le altezze per allineare gli avatar, poi attiva “Blocca piedi”.
3. Il tuo amico punta allo spazio libero accanto a te sul lato scelto e lo seleziona come farebbe per usare una sedia in VRChat. Si sdraia così al tuo fianco nella posa che hai scelto.
4. Se la sua visuale trema, chiedigli di alzarsi prima di regolare l’altezza.

**Attiva Sleep Together** · **La mia altezza a letto** · **Altezza dell’ospite**

| Menu | Pose |
| --- | --- |
| Destra | [Destra] Sul petto · [Destra] Gatto raccolto · [Destra] Abbraccio |
| Centro | [Centro] Supino · [Centro] Riposo regale · [Centro] Sul petto |
| Sinistra | [Sinistra] Sul petto · [Sinistra] Gatto raccolto · [Sinistra] Abbraccio |
| Ospite a destra | [Ospite a destra] Supino · [Ospite a destra] Riposo regale · [Ospite a destra] Sul petto · [Ospite a destra] Gatto raccolto · [Ospite a destra] Abbraccio |
| Ospite a sinistra | [Ospite a sinistra] Supino · [Ospite a sinistra] Riposo regale · [Ospite a sinistra] Sul petto · [Ospite a sinistra] Gatto raccolto · [Ospite a sinistra] Abbraccio |

Attiva o disattiva i blocchi di testa, braccia e piedi per decidere quali parti seguono i tuoi movimenti. Con «Blocca piedi» puoi muovere la testa mantenendo la posa della parte inferiore del corpo. Per specchiare una posa o regolarne l’altezza, attiva prima in Unity le funzioni corrispondenti.

## Dove configurare le opzioni

| Scheda | Impostazioni principali |
| --- | --- |
| Funzioni | Menu nel gioco, Modalità foto, respiro, icone e controllo del consumo di parametri |
| Pose | Pose da usare, ricerca, aggiunta, ordine, anteprima e regolazione animazione |
| Configurazione avatar | Correzioni del corpo, importazione di pose originali o movimenti personali e preset |

Attiva le funzioni necessarie prima di caricare l’avatar. Le voci con «Apri impostazioni» possono mostrare subito sotto le impostazioni dettagliate.

## Lingua dell’interfaccia e documentazione offline

Scegli la lingua in «Language / 言語», in cima all’Inspector. Una sola scelta si applica sia all’Inspector sia ai menu VRChat generati. Carica nuovamente l’avatar per cambiare la lingua nel gioco.

Senza una scelta esplicita viene usata la lingua del computer; se non è supportata, viene usato l’inglese. Sono supportati Windows, macOS e Linux. L’ultima scelta è salvata in EditorPrefs e riutilizzata negli altri progetti dello stesso utente del sistema su questo computer. Tutti gli strumenti di posa e gli avatar usano la stessa lingua. Cambiarla nell’Inspector di qualsiasi strumento aggiorna la preferenza comune; le scelte di lingua dei singoli avatar vengono ignorate. Non viene sincronizzata con altri computer. Il sistema di archiviazione della licenza rimane invariato. Il pulsante della lingua appare solo nella conferma iniziale di installazione se non è stata salvata una lingua. Le modifiche successive si effettuano nell’Inspector.

[🌐](../index.html)

## Controllo e regolazione delle pose

«Anteprima» su ogni voce di «Pose» mostra la posa nella Scene. Apri «Regolazione animazione» per regolare l’orientamento del corpo e le articolazioni guardando l’anteprima, quindi salva.

Anche la ricerca per nome, l’aggiunta di più animazioni e il cambio dell’ordine si effettuano in «Pose». Disattiva o elimina le pose che non ti servono.

L’anteprima semplice non esegue la build MA o NDMF: controlla lo stato finale, con abiti e altri sistemi, anche dopo la build dell’avatar.

### Adattare le pose alla corporatura

Puoi usare la regolazione automatica inclusa, ma non tutte le pose richiedono IK. «Abilita regolazione automatica degli arti» nella finestra di regolazione agisce globalmente; «Abilita IK per questa posa» agisce individualmente.

«Integra IK nelle regolazioni» salva il risultato automatico attuale in una nuova animazione di regolazione e disattiva l’IK della posa. Puoi poi rifinirla a mano. È disponibile quando regolazione globale e della posa sono attive ed esistono impostazioni IK applicabili.

### Icone delle pose

Attiva «Generare le icone delle pose» in «Funzioni» per aggiungere le immagini delle pose al menu nel gioco. La generazione delle immagini allunga la build. Per risparmiare spazio, attiva «Ridurre le dimensioni delle icone». Per Android le icone delle pose non vengono generate.

### Altezza piedi e Altezza suolo

Attiva le voci desiderate in «Funzioni > Funzioni del menu» in Unity: vengono aggiunte al menu «Impostazioni» di VRChat.

- **Altezza piedi**: regola l’altezza dal lato dei piedi mantenendo la testa ferma. Usala quando i piedi affondano nel pavimento o restano sollevati, oppure per allinearti all’altezza del partner.
- **Altezza suolo**: sposta verticalmente tutto il corpo, testa inclusa. 50% è l’altezza originale, 0% corrisponde a 3m sotto e 100% a 3m sopra. Per tornare all’altezza originale, riporta il valore intorno al 50%.

### Modalità foto

Puoi spostare il tuo avatar dove riesci a vederlo, regolarne la direzione e scattare foto.

1. In Unity attiva «Funzioni > Funzioni del menu > Modalità foto».
2. In VRChat apri «Modalità foto» e scegli la posa desiderata in «Scegli posa».
3. «Distanza» sposta l’avatar fino a 3m in avanti. Con una distanza maggiore di 0, l’avatar si rivolge verso di te.
4. Ruotalo con «Direzione» e, una volta trovata la posizione, attiva «Blocca piedi» se necessario. I piedi non vengono bloccati automaticamente all’avvio, così puoi regolare prima la posizione.
5. Al termine delle foto premi «Esci da foto». Distanza e direzione vengono azzerate e i piedi sbloccati.

Se hai aggiunto «Blocca gesti» al menu, puoi cambiare la forma delle mani anche nella Modalità foto.

Se cambi posizione e direzione soltanto nella tua vista, la Modalità foto non usa parametri sincronizzati. Per mostrare la stessa posizione e direzione anche agli altri, attiva in Unity «Funzioni > Funzioni pratiche > Sincronizzare la Modalità foto».

Se la tua testa scompare quando si avvicina e rende difficile scattare foto, attiva «Tenere visibile la testa in Modalità foto». Si applica alla tua vista durante le foto e ripristina la visualizzazione normale all’uscita.

### Specchio e Blocca gesti

- **Specchio**: attiva «Funzioni > Funzioni del menu > Specchio», poi inverti destra e sinistra della posa dal menu di VRChat.
- **Blocca gesti**: attiva «Funzioni > Funzioni del menu > Blocca gesti». Quando è attivo in VRChat, la forma delle dita impostata nella posa viene mantenuta anche mentre stringi i controller.

### Ridurre le deformazioni dovute alla rotazione della testa

Attiva «Funzioni > Funzioni pratiche > Ridurre le deformazioni dovute alla rotazione della testa». Usala quando, disattivando «Blocca testa», il corpo si deforma perché l’orientamento della testa è diverso da quello della posa originale.

## Precalcolo

«Aggiorna precalcolo» salva i menu e le animazioni generati, così la build dell’avatar può riutilizzarli ed essere più veloce. Senza precalcolo, la normale build genera comunque i dati necessari.

Dopo aver modificato pose o funzioni, guarda «Controlla impostazioni» nell’Inspector e, se usi il precalcolo, aggiornalo. Nascondere un avviso non aggiorna i dati generati.

## Note d’uso

- Il blocco delle pose durante il tracciamento completo del corpo non è supportato.
- Corporatura, abiti e modifiche possono richiedere altre regolazioni.
- Livelli Base particolari o altri sistemi di postura possono non integrarsi come previsto. Se i blocchi non funzionano, controlla anche «Configurazione avatar > Integrare i blocchi del tracciamento con altri strumenti».
- Movimento e rotazione della Modalità foto e altezza del suolo correggono anche i movimenti standard o personali senza posa selezionata. Verifica nel client VRChat la vista e i movimenti dopo le sostituzioni standard.
- «Disattivare l'oscillazione da fermo di VRChat» riguarda l’attesa standard, non ogni possibile causa di oscillazione.

Per segnalare un problema, indica le versioni del prodotto e di Unisaki Posing System, quelle di Unity, VRChat SDK, Modular Avatar e NDMF, l’avatar usato, i passaggi per riprodurlo e gli errori della Console.

[https://help.unisakistudio.jp/](https://help.unisakistudio.jp/)

## Condizioni d’uso

Usa questo prodotto soltanto dopo aver accettato le sue condizioni d’uso, redatte con la licenza VN3.

- [日本語 · PDF](../../../Documents/%E6%B7%BB%E3%81%84%E5%AF%9D%E3%83%84%E3%83%BC%E3%83%AB%E5%88%A9%E7%94%A8%E8%A6%8F%E7%B4%84%EF%BC%88%E6%97%A5%E6%9C%AC%E8%AA%9E%E7%89%88%EF%BC%89.pdf)
- [English · PDF](../../../Documents/SleepTogetherTermsOfUse%28English%29.pdf)
