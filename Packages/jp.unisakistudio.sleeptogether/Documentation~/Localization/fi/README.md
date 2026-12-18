# Sleep Together

2.0.0 · Ei vielä julkaistu

VRChatissa viereesi voi asettua makuulle kaksi ystävää, yksi kummallekin puolelle. Omat 9 asentoasi ja vieraiden 5 asentoa kummallakin puolella käyttävät yhteensä 13 animaatiota. Vieraiden ei tarvitse asentaa työkalua.

- [BOOTH-tuotesivu](https://yunisaki.booth.pm/items/3670993)
- [Muutosloki](CHANGELOG.md)

## Päivittäminen vanhemmasta versiosta

1. Varmuuskopioi koko Unity-projekti ja työskentele kopiossa.
2. Jos lisäsit työkalun suoraan vanhan asetusikkunan kautta, poista avatarista vanhat asetukset ja tallenna kohtaus. Jos käytit integraatioprefabia, jätä se paikalleen.
3. Jos käytät Kawaii Posingia, päivitä se ensin ALCOMissa tai VCC:ssä versioon 3.2.1 tai uudempaan.
4. Tuo asennusohjelma alla kuvatulla tavalla. Tarkista tuotteen nimi ikkunassa ”Siirtyminen aiemmasta versiosta”. Jos avatarin tietoja on, tarkista myös niiden kohdekansio. Siirto keskeytyy, jos ohjelma löytää lisättyjä tai muokattuja tiedostoja.
5. Vain luvallasi asennusohjelma siirtää kansion `UserGeneratedData`, jos se on olemassa, talteen sijaintiin `Assets/UniSakiStudio/SleepTogether_UserGeneratedData`. Sen jälkeen se siirtää vanhan kansion `Assets/UniSakiStudio/SleepTogether` ja tiedoston `SleepTogether.meta` roskakoriin ja lisää uuden version. Jos peruutat, vanhat tiedot säilyvät ennallaan.

Vanhan integraatioprefabin ja uuden prefabin GUID on sama. Viittaukset voivat tilapäisesti katketa. Älä korvaa kohtauksia tai prefabeja ennen kuin asennus on valmis ja alkuperäiset sijainnit ja viittaukset ovat palautuneet. Älä lisää jo paikallaan olevaa prefabia uudelleen.

## Asennus

1. Pura ostamasi ZIP-tiedosto ja tuo `添い寝ツール.unitypackage` Unityyn. Määritä lisenssi ja paketit ohjeiden mukaan.
2. Napsauta avataria hiiren kakkospainikkeella Hierarchy-ikkunassa. Valitse kohdasta “Unisaki Studio” toiminto “Lisää Sleep Together”. Esikatsele asennot Inspectorissa ennen avatarin lataamista palveluun.

Päivitä tämä tuote ja Unisaki Posing System samalla kertaa ALCOMissa tai VCC:ssä.

Unisaki Posing System `^3.3.4`

Vaatimukset ovat Unity 2022.3, VRChat Avatars SDK 3.10.4 tai uudempi, Modular Avatar 1.x vähintään 1.16.2 ja NDMF 1.x vähintään 1.14.8. Päivitä tarvittavat paketit yhdessä VCC:llä tai ALCOMilla.

## Pelin perusohjaimet

1. Ota “Sleep Together päälle/pois” käyttöön Expressions-valikossa. Valitse oma paikkasi ja asentosi kohdassa “Asentoasetukset” ja ystäväsi asento kohdassa “Vieras oikealla” tai “Vieras vasemmalla”.
2. Säädä molemmat avatarit samalle korkeudelle ja ota “Lukitse jalat” käyttöön.
3. Ystäväsi osoittaa vapaata kohtaa vieressäsi valitsemallasi puolella ja valitsee sen samalla tavoin kuin tuolin VRChatissa. Hän asettuu viereesi makuulle valitsemaasi asentoon.
4. Jos ystäväsi näkymä tärisee, pyydä häntä nousemaan ylös ennen kuin säädät korkeutta.

**Sleep Together päälle/pois** · **Oma makuukorkeus** · **Vieraan makuukorkeus**

| Valikko | Asennot |
| --- | --- |
| Oikea | [Oikea] Rintaa vasten · [Oikea] Kissa kerällä · [Oikea] Halaus |
| Keskellä | [Keskellä] Selällään · [Keskellä] Kuninkaan lepo · [Keskellä] Rintaa vasten |
| Vasen | [Vasen] Rintaa vasten · [Vasen] Kissa kerällä · [Vasen] Halaus |
| Vieras oikealla | [Vieras oikealla] Selällään · [Vieras oikealla] Kuninkaan lepo · [Vieras oikealla] Rintaa vasten · [Vieras oikealla] Kissa kerällä · [Vieras oikealla] Halaus |
| Vieras vasemmalla | [Vieras vasemmalla] Selällään · [Vieras vasemmalla] Kuninkaan lepo · [Vieras vasemmalla] Rintaa vasten · [Vieras vasemmalla] Kissa kerällä · [Vieras vasemmalla] Halaus |

Vaihtamalla pään, käsivarsien ja jalkojen lukituksia voit säätää, mitkä kehonosat seuraavat liikkeitäsi. Kun ”Lukitse jalat” on käytössä, voit liikuttaa päätä alavartalon pysyessä asennossaan. Jos haluat peilata asennon tai säätää sen korkeutta, ota vastaavat toiminnot käyttöön Unityssa etukäteen.

## Asetusten sijainti

| Välilehti | Tärkeimmät asetukset |
| --- | --- |
| Toiminnot | Pelinsisäisen valikon lisäykset, Kuvatila, hengitys, kuvakkeet ja parametrien käytön tarkistus |
| Asennot | Käytettävät asennot, haku, lisääminen, järjestäminen, esikatselu ja animaatiosäätö |
| Avatarin asetukset | Kehon korjaus, alkuperäisen asennon ja omien liikkeiden tuonti, esiasetukset |

Ota tarvitsemasi toiminnot käyttöön ennen kuin lataat avatarin palveluun. Kohdissa, joissa on ”Avaa asetukset”, voit näyttää tarkemmat asetukset kohdan alla.

## Näyttökieli ja offline-ohjeet

Valitse näyttökieli Inspectorin yläosasta kohdasta ”Language / 言語”. Sama valinta koskee Inspectoria ja luotavaa VRChat-valikkoa. Lataa avatar uudelleen palveluun, jotta pelissä näkyvä kieli vaihtuu.

Jos kieltä ei ole valittu, käytetään tietokoneen kieltä tai englantia, jos kieltä ei tueta. Windows, macOS ja Linux ovat tuettuja. Viimeksi valittu kieli tallennetaan EditorPrefsiin, ja sitä käytetään myös tämän tietokoneen saman käyttöjärjestelmäkäyttäjän muissa projekteissa. Kaikki poseeraustyökalut ja avatarit käyttävät samaa kieltä. Kielen vaihtaminen minkä tahansa työkalun Inspectorissa päivittää yhteisen asetuksen; avatarikohtaisia kielivalintoja ei käytetä. Valintaa ei synkronoida muihin tietokoneisiin. Lisenssin tallennustapa ei muutu. Kielipainike näkyy vain ensimmäisessä asennusvahvistuksessa, jos kieltä ei ole tallennettu. Myöhemmät kielenvaihdot tehdään Inspectorissa.

[🌐](../index.html)

## Asentojen tarkistaminen ja säätäminen

”Asennot”-välilehdellä kunkin asennon kohdalla oleva ”Esikatselu” näyttää asennon Scenessä. Kun avaat kohdan ”Animaatiosäätö”, voit säätää kehon suuntaa ja niveliä esikatselun aikana ja tallentaa tuloksen.

Myös asentojen nimien haku, useiden animaatioiden lisääminen ja järjestyksen muuttaminen tehdään ”Asennot”-välilehdellä. Poista tarpeettomat asennot käytöstä tai poista ne kokonaan.

Kevyt esikatselu ei suorita MA:n ja NDMF:n koontikäsittelyä, joten tarkista lopputulos asuineen ja muine toimintoineen myös avatarin koonnin jälkeen.

### Sovittaminen avatarin mittasuhteisiin

Mukana tulevaa raajojen automaattisäätöä voi käyttää, mutta kaikki asennot eivät tarvitse IK:ta. Animaatiosäätöikkunan ”Ota raajojen automaattinen säätö käyttöön” kytkee toiminnon yleisesti ja ”Ota IK käyttöön tälle asennolle” kytkee sen asentokohtaisesti.

”Tallenna IK säätöihin” kirjoittaa senhetkisen automaattisäätötuloksen uuteen säätöanimaatioon ja poistaa kyseisen asennon IK:n käytöstä. Voit viimeistellä tuloksen tämän jälkeen käsin. Toiminto on käytettävissä, kun yleinen ja asentokohtainen automaattisäätö ovat käytössä ja sopivat IK-asetukset löytyvät.

### Asentojen kuvakkeet

Kun otat ”Toiminnot”-välilehdellä käyttöön asetuksen ”Luo asentokuvakkeet”, pelinsisäiseen valikkoon lisätään asentojen kuvat. Koonti kestää kuvien luomisen verran pidempään. Jos haluat säästää tilaa, ota käyttöön ”Pienennä kuvakkeita”. Androidille asentokuvakkeita ei luoda.

### Jalkojen korkeus ja lattian korkeus

Kun otat haluamasi kohdat käyttöön Unityn kohdassa ”Toiminnot > Valikkotoiminnot”, ne lisätään VRChatin ”Asetukset”-valikkoon.

- **Jalkojen kork.**: säätää jalkojen puolen korkeutta pitäen pään paikallaan. Käytä sitä, kun jalat uppoavat lattiaan tai leijuvat sen yläpuolella tai kun haluat sovittaa korkeuden kumppanin kanssa.
- **Lattian kork.**: siirtää koko kehoa pää mukaan lukien ylös ja alas. 50% on alkuperäinen korkeus, 0% on 3m alempana ja 100% on 3m ylempänä. Palauta arvo lähelle 50%, kun haluat palata alkuperäiseen korkeuteen.

### Kuvatila

Voit siirtää oman avatarisi paikkaan, jossa näet sen, säätää sen suuntaa ja ottaa kuvia.

1. Ota Unityssa käyttöön ”Toiminnot > Valikkotoiminnot > Kuvatila”.
2. Avaa VRChatissa ”Kuvatila” ja valitse haluamasi asento kohdasta ”Valitse asento”.
3. Siirrä avataria kohdasta ”Etäisyys” enintään 3m eteenpäin. Kun etäisyys on suurempi kuin 0, avatar kääntyy sinua kohti.
4. Kierrä avataria kohdasta ”Suunta” ja ota tarvittaessa ”Lukitse jalat” käyttöön, kun paikka on kohdallaan. Jalkoja ei lukita automaattisesti alussa, joten voit säätää paikkaa ennen lukitusta.
5. Kun olet valmis, paina ”Lopeta kuvaus”. Etäisyys ja suunta palautuvat ja jalkojen lukitus vapautuu.

Jos olet lisännyt valikkoon kohdan ”Eleet pois”, voit vaihtaa käden asentoa myös Kuvatilassa.

Kun muutat sijaintia ja suuntaa vain omalla näytölläsi, Kuvatilan synkronoituja parametreja ei käytetä. Jos haluat muidenkin näkevän saman sijainnin ja suunnan, ota Unityssa käyttöön ”Toiminnot > Lisätoiminnot > Synkronoi Kuvatila”.

Jos oma pääsi katoaa näkyvistä lähelle tullessaan ja kuvaaminen on vaikeaa, ota käyttöön ”Pidä pää näkyvissä Kuvatilassa”. Asetus vaikuttaa omaan näkymääsi kuvauksen aikana, ja sen jälkeen näkymä palaa tavalliseksi.

### Peilaa ja Eleet pois

- **Peilaa**: ota käyttöön ”Toiminnot > Valikkotoiminnot > Peilaa” ja vaihda asennon vasen ja oikea puoli VRChatin valikosta.
- **Eleet pois**: ota käyttöön ”Toiminnot > Valikkotoiminnot > Eleet pois”. Kun toiminto on käytössä VRChatissa, asentoon määritetty sormien asento säilyy, vaikka puristaisit ohjaimia.

### Pään suunnasta johtuvan asennon vääristymän vähentäminen

Ota käyttöön ”Toiminnot > Lisätoiminnot > Vähennä pään kierrosta aiheutuvaa asennon vääristymää”. Käytä sitä, kun kehon asento vääristyy pään lukituksen vapauttamisen jälkeen, koska pään suunta poikkeaa alkuperäisestä asennosta.

## Esikoonti

Kun tallennat valikoiden ja animaatioiden luontitulokset valitsemalla ”Päivitä esikoonti”, niitä voidaan käyttää uudelleen avatarin koonnissa ja käsittely nopeutuu. Ilman esikoontiakin tarvittavat tiedot luodaan tavallisen koonnin aikana.

Kun olet muuttanut asentoja tai toimintoja, katso Inspectorin kohta ”Tarkista asetukset” ja päivitä esikoonti, jos käytät sitä. Varoituksen piilottaminen ei päivitä luotuja tietoja.

## Huomioita käytöstä

- Asennon lukitusta kokovartaloseurannassa ei tueta.
- Mittasuhteet, asu ja avatarin muutokset voivat edellyttää lisäsäätöjä.
- Erityiset Base-tasot tai muut asentoa muuttavat toiminnot eivät välttämättä yhdisty odotetusti. Jos lukitus ei toimi, tarkista myös ”Avatarin asetukset > Yhdistä seurantalukitukset muihin työkaluihin”.
- Kuvatilan liike, kierto ja lattian korkeus korjaavat myös oletus- ja omia liikkeitä silloin, kun asentoa ei ole valittu. Tarkista näkymän sekä oletusliikkeiden korvaamisen jälkeinen toiminta käytännössä VRChatissa.
- ”Poista VRChatin oletushuojunta” koskee oletusarvoista joutokäyntiliikettä. Se ei pysäytä kaikista muista syistä syntyvää huojuntaa.

Liitä virheilmoitukseen tämän tuotteen ja Unisaki Posing Systemin versiot, Unityn, VRChat SDK:n, Modular Avatarin ja NDMF:n versiot, käytetty avatar, toistamisohjeet sekä Consolen virheteksti.

[https://help.unisakistudio.jp/](https://help.unisakistudio.jp/)

## Käyttöehdot

Käytä tätä tuotetta vasta hyväksyttyäsi sen käyttöehdot, jotka on laadittu VN3-lisenssin pohjalta.

- [日本語 · PDF](../../../Documents/%E6%B7%BB%E3%81%84%E5%AF%9D%E3%83%84%E3%83%BC%E3%83%AB%E5%88%A9%E7%94%A8%E8%A6%8F%E7%B4%84%EF%BC%88%E6%97%A5%E6%9C%AC%E8%AA%9E%E7%89%88%EF%BC%89.pdf)
- [English · PDF](../../../Documents/SleepTogetherTermsOfUse%28English%29.pdf)
