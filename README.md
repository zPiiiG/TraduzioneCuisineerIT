<div align="center">

# Traduzione italiana di Cuisineer

Tutti i testi del gioco in italiano: dialoghi, menù, missioni, ricette, armi e nemici.

[![Stelle](https://img.shields.io/github/stars/zPiiiG/TraduzioneCuisineerIT?style=for-the-badge&logo=github&label=Stelle&color=0a7bbb&cacheSeconds=3600)](https://github.com/zPiiiG/TraduzioneCuisineerIT/stargazers)
[![Download](https://img.shields.io/github/downloads/zPiiiG/TraduzioneCuisineerIT/total?style=for-the-badge&logo=github&label=Download&color=4c1&cacheSeconds=3600)](https://github.com/zPiiiG/TraduzioneCuisineerIT/releases)
[![Versione](https://img.shields.io/github/v/release/zPiiiG/TraduzioneCuisineerIT?style=for-the-badge&label=Versione&color=b5562b&cacheSeconds=3600)](https://github.com/zPiiiG/TraduzioneCuisineerIT/releases/latest)
[![Frasi tradotte](https://img.shields.io/badge/Frasi_tradotte-6405%2F6405-4c1?style=for-the-badge)](#)

### [⬇️ Scarica la traduzione (Cuisineer-Italiano.zip)](https://github.com/zPiiiG/TraduzioneCuisineerIT/releases/latest/download/Cuisineer-Italiano.zip)

</div>

### 📦 Download

| ⬇️ Download | #️⃣ Download totali | 🛡️ VirusTotal |
|:---:|:---:|:---:|
| [Cuisineer-Italiano.zip](https://github.com/zPiiiG/TraduzioneCuisineerIT/releases/latest/download/Cuisineer-Italiano.zip) | [![Download](https://img.shields.io/github/downloads/zPiiiG/TraduzioneCuisineerIT/total?label=&color=4c1&cacheSeconds=3600)](https://github.com/zPiiiG/TraduzioneCuisineerIT/releases) | [![VirusTotal](https://img.shields.io/badge/VirusTotal-0_rilevamenti-4c1?logo=virustotal)](https://www.virustotal.com/gui/file/6a4e55c50733a1fc55560191645efdb3e6fedba17fb05dfba29ac047dd9068ab) |

Lo zip contiene solo script di testo (PowerShell, C# e file .bat) che puoi aprire e leggere: nessun eseguibile e nessun file del gioco.
Il link all'analisi VirusTotal e l'impronta SHA-256 del file sono nella [pagina della release](https://github.com/zPiiiG/TraduzioneCuisineerIT/releases/latest).

Traduzione amatoriale del gioco **Cuisineer** (versione PC/Steam), fatta con l'aiuto dell'IA e rivista a mano.

> Non è una traduzione ufficiale e non è collegata agli sviluppatori o agli editori del gioco.
> Serve una copia originale di Cuisineer: questo progetto **non contiene file del gioco né i testi originali**.
> I testi inglesi necessari vengono letti dalla copia installata sul tuo PC.

## Come funziona

Il gioco non prevede l'italiano, quindi la mod **sostituisce il portoghese (Brasile)** con l'italiano
e rinomina la voce del menù in "Italiano". Le altre lingue restano invariate.
Prima di modificare qualcosa, l'installer salva una copia dei file originali nella cartella `backup_originali`.

## Installazione

1. Scarica **[Cuisineer-Italiano.zip](https://github.com/zPiiiG/TraduzioneCuisineerIT/releases/latest/download/Cuisineer-Italiano.zip)** ed estrailo in una cartella qualsiasi.
2. Chiudi Cuisineer.
3. Apri la cartella `mod` e fai doppio clic su **`Installa-Italiano.bat`**.
   - Se Windows chiede i permessi di amministratore, accetta: servono per scrivere nella cartella di Steam.
   - Se il gioco non è installato nel percorso predefinito
     (`C:\Program Files (x86)\Steam\steamapps\common\Cuisineer`), apri PowerShell nella cartella `mod` e lancia:
     ```powershell
     .\Installa-Italiano.ps1 -GameDir "D:\percorso\di\Cuisineer"
     ```
4. Avvia il gioco e scegli **Italiano** in Impostazioni > Lingua.

### Disinstallazione

Doppio clic su **`mod\Ripristina-Originale.bat`**: rimette i file originali salvati nel backup.
In alternativa puoi usare "Verifica integrità dei file" da Steam.

### Dopo un aggiornamento del gioco

Gli aggiornamenti di Steam sovrascrivono i file modificati e il gioco torna al portoghese.
Basta rilanciare `Installa-Italiano.bat`: l'installer si accorge dell'aggiornamento e rifà il backup.
Se l'aggiornamento aggiunge nuove frasi, l'installer si ferma e avvisa: la traduzione andrà aggiornata.

## Correggere la traduzione

Alcune frasi (giochi di parole, battute, nomi inventati) sono segnate come **dubbie**.
Per rivederle c'è uno strumento grafico che mostra ogni frase con tutto il contesto:

1. Fai doppio clic su **`strumento_revisione\Prepara-Strumento.bat`**.
   Legge i testi originali (inglese, e francese/spagnolo/tedesco/portoghese come riferimento) dalla tua copia del gioco
   e li salva solo sul tuo PC.
2. Apri **`strumento_revisione\index.html`** nel browser.
3. Per ogni frase vedi la chiave del testo, il personaggio che parla, l'originale inglese, le altre lingue ufficiali,
   le frasi vicine nel gioco e la nota del traduttore. Puoi modificare l'italiano: le modifiche si salvano da sole nel browser.
4. Quando hai finito, premi **Esporta traduzione_it.json**, copia il file scaricato nella cartella `traduzione`
   (sostituendo quello esistente) e rilancia `Installa-Italiano.bat`.

Lo strumento controlla anche che i segnaposti (`{0}`, `{1}`...), i codici `@...` e gli a capo (`\n`) siano rimasti uguali all'originale:
se mancano, il gioco potrebbe mostrare il testo in modo sbagliato.

## Scelte di traduzione

- Nomi di personaggi, città e del ristorante (Potato Palace) sono lasciati come nell'originale.
- Ankhiluun, Porcini e Doufu usano i pronomi they/them: in italiano sono resi con forme neutre, senza schwa.
- I giochi di parole sono adattati quando possibile; i casi più liberi sono segnati come dubbi, con una nota.

## Contenuto

| Cartella | Cosa contiene |
|---|---|
| `mod/` | installer, disinstallazione e il patcher (C#, compilato al volo da PowerShell) |
| `traduzione/traduzione_it.json` | la traduzione italiana: per ogni riga indice, chiave, testo italiano, eventuale dubbio e nota |
| `strumento_revisione/` | lo strumento di revisione (pagina HTML) e lo script che ne prepara i dati |

## Requisiti

- Windows 10 o 11 con PowerShell (già incluso in Windows).
- Cuisineer per PC (Steam). Testato sulla versione con Unity 2020.3.49.

## Crediti

Cuisineer è un gioco di BattleBrew Productions. Tutti i diritti sul gioco e sui testi originali appartengono ai rispettivi proprietari.
