# Bildstil Perry Rhodan

Stand: 2026-12-28, fünfte Fassung.

Dieser Leitfaden beschreibt, wie Bilder aus dem Perry-Rhodan-Universum aussehen sollen. Er ergänzt den allgemeinen FUTR-Bildstil (`.claude/skills/civgallery/style.md`) um alles, was nur für dieses Universum gilt. Wo beide sich widersprechen, gilt für Perry-Rhodan-Bilder dieser Leitfaden.

Der Leitfaden wird schrittweise entwickelt: zuerst aus der Bildrecherche, dann aus der Verfeinerung der Bilder. Die erste Fassung stammt aus der Galerie zum Großen Imperium 2040, die zweite ergänzt die Ergebnisse der Galerie zum Solaren Imperium 2040. Jede Angabe ist gekennzeichnet:

- **Kanon:** in den Quellen belegt.
- **Vorgabe:** Entscheidung von Heiner Wolf, wo die Quellen schweigen oder wo die Bilder sonst falsch geraten.
- **Erfahrung:** aus fehlgeschlagenen und korrigierten Bildern abgeleitet.

## Grundsätze

- **Motiv aus der Vorlage, Stil nicht** (Vorgabe). Titelbilder und Innenillustrationen der Hefte liefern Motiv, Form und Farbe. Ihr gemalter Stil der 1960er wird nicht übernommen. Jedes Bild ist fotorealistisch.
- **Titelbilder nur zur Recherche** (Vorgabe). Titelbilder und Illustrationen dienen der Recherche: Was sie zeigen, wird in Worten in den Prompt übernommen. Als Vorlagebild für den Bildgenerator dienen nur Fotografien (siehe Variante E). Früher wurde ein Titelbild ohne Hefttitel, Preis, Nummer und Serienschriftzug als Referenzbild verwendet; das machte die Ergebnisse gemalt.
- **Modernisierung** (Vorgabe). Keine Blechroboter mit Nieten und Schlauchgelenken, keine Raketenflossen, keine Glashelme, keine Raumanzüge wie Taucheranzüge, keine Zeigerinstrumente, Kippschalter und Bandspulen, keine Kettenpanzer, keine Autos und Uniformschnitte der Nachkriegszeit. Raumschiffe sind moderne Großraumschiffe im richtigen Maßstab. Technik zeigt sich durch Felder, Holoprojektionen, glatte Bedienflächen und Antigrav. „Sieht nach 60er Jahren aus“ ist ein Grund für eine Korrektur.
- **Keine Fantasy, kein Mittelalter** (Erfahrung). Bildgeneratoren machen aus Händlern mit rotem Bart Fantasy-Zwerge, aus einem Hafenviertel einen mittelalterlichen Basar und aus einer Thronhalle eine Kathedrale. Jeder Prompt schließt das ausdrücklich aus.
- **Keine fliegenden Untertassen** (Erfahrung). Kleine Schiffe, Beiboote, Gleiter und Roboter geraten leicht zu Untertassen. Gleiter sind schlanke Antigravfahrzeuge ohne Flügel und Flossen.
- **Persönliche Fahrzeuge** (Vorgabe). Sie haben verschiedene, interessante Formen, etwa Tropfen, aufrechte Kapsel oder offener Schlitten.
- **Maßstab** (Erfahrung). Große Figuren, große Fenster und große Roboter neben einem Schiff lassen ein 800-m-Schiff wie ein 60-m-Boot wirken. Neben einem Großraumschiff sind Personen kaum sichtbare Punkte, Schleusen und Geschütze klein im Verhältnis zum Rumpf.

## Bildstil · Variante D – Fotografie im All

Der allgemeine FUTR-Bildstil kennt die Varianten A, B und C (`.claude/skills/civgallery/style.md`). Alle drei sind Reportagefotos, gedacht für Szenen auf Planeten, in Städten, Hallen und Schiffen. Für Szenen im freien Weltraum (Raumschlachten, Flotten, Schiffe vor Sternen und Sonnen) gibt es hier zusätzlich die Variante D (Vorgabe). Sie zeigt die Szene wie eine echte Aufnahme aus dem All: wie Astronomiefotografie und wie die NASA-Fotos der ISS. Variante D entsteht nur aus der Beschreibung in diesem Abschnitt, ohne ein früheres eigenes Bild als Vorbild oder Vorlage (Vorgabe). Als Vorlagen dienen nur echte Fotos, im Auftragsordner der Galerie Großes Imperium 8000 v. u. Z. unter `ref-astro/`: Sonnenbilder des Solar Dynamics Observatory, ISS-Fotos, die schwarze Kachelseite des Starship SN20.

- **Sonnen** (Vorgabe). Sie sehen aus wie die Sonne in gefilterten Teleskopaufnahmen (SDO/AIA 304 Å rotorange oder 171 Å golden), nicht wie Feuerbälle:
  - fein gekörnte, fleckige Oberfläche mit helleren aktiven Gebieten, dunklen Filamenten und einzelnen kleinen Sonnenflecken, zum Rand hin dunkler (Randverdunkelung)
  - am Rand zarte Protuberanzen, Bögen und Schleifen entlang der Magnetfeldlinien, feine Spicules, über aktiven Gebieten schwache Koronabögen
  - keine züngelnden Flammen, kein Feuer
  - Materieströme zwischen Sternen sind verdrillte Plasmafilamente wie eine riesige Protuberanz, keine farbigen Nebel
- **Himmel** (Vorgabe). Tiefschwarz. Bei einer Belichtung für sonnenbeschienene Schiffe sind kaum Sterne zu sehen, höchstens wenige schwache Punkte. Keine Sternwolken, keine Nebel, kein Dunst, kein Leuchten um irgendetwas.
- **Licht auf Schiffen** (Vorgabe). Licht kommt nur von den Sonnen im oder außerhalb des Bildes, aus einer erkennbaren Richtung:
  - die der Sonne zugewandte Seite hell und scharf, in der echten Farbe des Materials, mit kleinen, harten Glanzpunkten auf Metall
  - eine klare Schattengrenze quer über jeden Rumpf, wie bei einem Mond
  - der Ringwulst wirft einen Schatten auf die untere Halbkugel, Aufbauten werfen kurze harte Schatten
  - die abgewandte Seite im tiefen Schatten, aber nicht ganz schwarz: eine sehr schwache, leicht kühle Aufhellung aus Kamerarichtung, etwa 5 bis 10 Prozent der Sonnenhelligkeit, hält Platten, Gürtel und Triebwerke gerade noch lesbar
  - im Schatten treten Fenster- und Positionslichter hervor
  - kein Rundumlicht, keine Lichtkanten, keine leuchtenden Umrisse
- **Schwarze Rümpfe** (Vorgabe). Ein matt schwarzer Rumpf wie bei den Maahk-Walzen ist im Licht kein schwarzes Loch. Er wirkt anthrazit wie die Kachelseite von Starship: Platten und Fugen bleiben lesbar, die Platten unterscheiden sich leicht im Ton, wo das Licht streift, entsteht ein grauer Schimmer. Ganz schwarz ist nur die abgewandte Seite.
- **Kampf im Vakuum** (Vorgabe):
  - Strahlen sind dünne, scharfe, gerade Lichtlinien ohne Glühen
  - Schutzschirme sind blasse, dünne, durchsichtige Hüllen, keine dicken leuchtenden Umrisse
  - eine Explosion ist ein kurzer, weißglühender, kugelförmiger Gasblitz mit Splittern und Funken, die gerade nach außen fliegen, kein Feuer, kein Rauch, kein rollender Feuerball
  - ein getroffenes Schiff zeigt ein Loch mit weißglühenden Rändern und austretendem Gas, keine Flammen
  - Wracks liegen im selben Sonnenlicht wie die Schiffe, ihre Bruchkanten glühen dunkelrot, wo sie noch heiß sind
- **Kamera** (Vorgabe). Langes Teleobjektiv von einem Schiff in der Nähe: alles scharf von vorn bis hinten, keine Unschärfe, kein Bokeh, keine Vignette, kein künstliches HDR, feines Sensorkorn.
- **Belichtung** (Erfahrung). Eine echte Kamera kann gleißende Sonnen nicht zugleich mit Oberflächendetails und richtig belichtete Schiffe zeigen. Die Sonnen werden deshalb wie gefilterte Teleskopaufnahmen beschrieben, die Schiffe wie in normaler Belichtung.
- **Gleichmäßig ausgeleuchtet** (Erfahrung). Auch mit Vorlagen leuchtet der Bildgenerator die Schiffe zuerst fast gleichmäßig von vorn aus, wie ein Studio-Rendering. Geholfen hat ein zweiter Durchgang nur für das Licht: Lage der Sonnen in Pixeln, Richtung je Schiff, Schattengrenze und Stärke der Aufhellung angeben.
- **Alles wird dunkel** (Erfahrung). Beim Neubeleuchten färbt der Bildgenerator leicht das ganze Material dunkel, und aus hellem Arkonstahl wird Anthrazit. Geholfen hat, die sonnenbeschienenen Flächen ausdrücklich hell und hellgrau zu verlangen („mindestens so hell wie vorher“). Wo zwei Versuche je zur Hälfte stimmten, wurden sie gemischt: oben der helle, unten der dunkle.
- **Vorlagen** (Erfahrung). Das Bildwerkzeug nimmt nur etwa fünf Vorlagen an. Wichtig sind eine Sonnenaufnahme, ein ISS-Foto mit harten Schatten und bei schwarzen Rümpfen das Starship-Foto.

## Bildstil · Variante E – Fotorealismus

Variante E gilt für alle Bilder auf Planeten, in Städten, Hallen und Schiffen (Vorgabe). Sie verschärft die Reportagefotos der Varianten A bis C: Das Bild soll aussehen wie ein echtes Foto eines Fotografen, der dabei war, nicht wie ein Heftumschlag. Die Regeln zu Vorlagen, Spiegelungen und Kugelform gelten auch für Variante D im All. Vorbild ist iconic-02 v10 der Galerie Großes Imperium 8000 v. u. Z. (Atlan vor den Atlantern), dazu industry-04 v11 (Reparaturdock von Trantagossa) für Innenräume mit Fenster. Menschen, Landschaft, Raumschiff und Licht sollen künftig so aussehen wie in iconic-02 v10.

### Vorlagen und Vorgehen

- **Nur Fotografien als Vorlagen** (Vorgabe). Keine gezeichneten oder gemalten Vorlagen: keine Titelbilder, keine Innenillustrationen, keine eigenen früheren Bilder im gemalten Stil, keine Beispielbilder aus diesem Leitfaden. Die hier genannten Vorbilder (K-224-33, NEO 34, Haluter Probe E) werden in Worten beschrieben, nicht als Bild mitgegeben. Motiv, Form und Aussehen von Schiffen, Völkern und Uniformen kommen nur aus dem Text dieses Leitfadens. Erprobte Fotovorlagen im Auftragsordner der Galerie Großes Imperium 8000 v. u. Z.: `ref-photo/sts135-s-037.jpg` (Menschenmenge auf einer Wiese, riesiges Fahrzeug fern im Dunst), `ref-photo/AFRC2026-0071-05.jpg` (Menschen in hartem Sonnenlicht), `ref-astro/starship-sn20-black-tiles.jpg` (Metallkörper im Sonnenlicht, Menschen klein daneben), für Sonnen die SDO-Aufnahmen in `ref-astro/`.
- **Gemalte Vorlagen färben ab** (Erfahrung). Eine einzige gemalte Vorlage macht das ganze Ergebnis gemalt, auch mit „fotorealistisch“ im Prompt. iconic-02 v07 und industry-04 v08 blieben gemalt, solange gemalte Bilder unter den Vorlagen waren.
- **Neu erzeugen statt übermalen** (Erfahrung). Ein gemaltes Bild wird durch Bearbeiten nicht zum Foto. Geholfen hat ein neues Bild mit Fotovorlagen und einer genauen Kamerabeschreibung (iconic-02 v08, industry-04 v10). Danach werden Einzelheiten in Ausschnitten verbessert: Schiff, Personen, Gebäude je ein Ausschnitt, möglichst quadratisch, mit weichem Rand zurückgesetzt.
- **Kamera im Prompt** (Erfahrung). Der Prompt beschreibt die Aufnahme wie ein Fotograf: Vollformat-Reportagekamera, 35 mm, aus der Hand in Augenhöhe, Standort mitten in der Menge, Abstand zur Hauptfigur in Metern, f/8, 1/500 s, ISO 100, eine einzige Belichtung, feines Sensorkorn. Dazu die Größe der Hauptfigur in Prozent der Bildhöhe (in iconic-02 etwa 22 Prozent), sonst rückt der Generator sie groß nach vorn.
- **Ein Moment, keine Aufstellung** (Erfahrung). Ausdrücklich verlangen: ein zufälliger Augenblick, niemand posiert. Ausdrücklich ausschließen: Gemälde, Illustration, Heftumschlag, Buchcover, Concept Art, Spielgrafik, Matte Painting, Filmplakat, Heldenpose, symmetrischer Bildaufbau, Lichtkanten, Leuchten, HDR, übersättigte Farben, glatt retuschierte Haut.

### Jede Eigenschaft benennen

- **„Fotorealistisch“ allein reicht nicht** (Erfahrung). Der Generator zeigt nur, was im Prompt ausdrücklich steht. Wer „viele Menschen“, „fotorealistisches Gesicht“ oder „gealtertes Metall“ schreibt, bekommt einen Durchschnitt: geklonte Mengen, glatte Gesichter, Chrom. Deshalb wird jede Eigenschaft, die man sehen will, einzeln benannt.
- **Erst überlegen, dann beschreiben** (Vorgabe). Vor dem Prompt kommt ein Schritt mit Recherche und Nachdenken: Was macht diese Eigenschaft in dieser Szene aus? Das Ergebnis wird im Prompt Punkt für Punkt ausgeschrieben.
- **Mengen** (Vorgabe). Nicht „viele Menschen laufen durcheinander“, sondern zuerst klären, was Menschen an diesem Ort zu dieser Stunde tun, und dann diese Tätigkeiten einzeln an Personen und Gruppen verteilen. Zum Beispiel trägt einer eine Kiste, zwei streiten über ein Gerät, eine Frau zieht ein Kind weiter, einer wartet und schaut auf sein Armband, ein Techniker kniet an einer Luke. Dazu kommen Haltung, Blickrichtung, Abstand und Lücken zwischen den Gruppen sowie die Reihen weiter hinten. Was nicht beschrieben ist, wird geklont (iconic-09, industry-03).
- **Gesichter** (Vorgabe). Nicht „fotorealistisches Gesicht“, sondern die Merkmale eines echten Gesichts ausschreiben:
  - Alter, Hautton und Hautbild: Poren, Fältchen, Sonnenflecken, Rasur, Schweiß, gerötete Nase oder Wangen
  - leichte Unsymmetrie
  - Form und Stellung von Augen, Lidern und Brauen, Lachfalten, Augenringe
  - Nase, Lippen, Zähne, Ohren
  - Haaransatz, Strähnen, Wind
  - Ausdruck des Augenblicks
  - Licht auf dem Gesicht

  Weil diese Merkmale den Typ und damit die Person festlegen, werden sie für jede Person im Bild eigens beschrieben, die fotorealistisch erkennbar sein soll. Zwei Personen bekommen nie dieselbe Beschreibung.
- **Jedes Element einzeln durchgehen** (Vorgabe). Wird für ein Bild Variante E gewählt, wird jedes Element im Bild mit zwei Fragen durchgegangen. Welche Eigenschaften soll es haben? Welche Einzelheiten machen es echt? Echt machen es vor allem Gebrauchsspuren und kleine Fehler:
  - bei Haut Unreinheiten, Pickel, Narben, Muttermale, Bartstoppeln
  - bei Haaren einzelne abstehende und verirrte Haare, ungleich lange Strähnen, Wirbel
  - bei Kleidung ein loser Faden, ein Fleck, eine schief sitzende Tasche
  - bei Geräten ein abgegriffener Griff, eine fehlende Schraube, ein Aufkleber
  - bei Wänden ein Riss, eine Ausbesserung in anderem Farbton

  Diese Einzelheiten werden Element für Element im Prompt beschrieben.
- **Auf alle Bereiche übertragen** (Vorgabe). Dasselbe gilt für alles, was echt aussehen soll:
  - **Kleidung:** Stoff, Naht, Falten, Abnutzung, Schmutz
  - **Hände:** Fingerzahl, Haltung, was sie greifen
  - **Metall:** Legierung, Schweißnähte, Ruß, Schlieren, Kratzer, Glanzpunkte
  - **Boden:** Gras, Staub, Spuren, Pfützen
  - **Gebäude:** Material, Fenster, Leitungen, Reparaturen
  - **Licht:** Quelle, Richtung, Farbe, harte oder weiche Schatten
  - **Luft:** Dunst, Staub, Dampf

  Was die Szene nicht braucht, bleibt weg. Was sie braucht, steht im Prompt.

### Menschen

Unterschiede zwischen iconic-02 v07 (gemalt) und v10 (Foto):

| | v07, so nicht | v10, so ja |
|---|---|---|
| Anordnung | sechs Offiziere in einer Reihe, gleich groß, alle blicken in dieselbe Richtung | lose Gruppen, Blicke in verschiedene Richtungen, einer schaut auf das Gerät am Handgelenk, Personen überdecken sich |
| Gesichter und Körper | gleiche Gesichter, glatte Haut, gleiche Statur | verschiedene Alter zwischen dreißig und sechzig, verschiedene Statur, wettergegerbte Haut mit Poren und Falten |
| Haare | ordentlich, alle gleich frisiert, teils blond | Wind in Haaren und Kleidung, abstehende Strähnen |
| Kleidung | sauber, neu, alle Uniformen gleich, Holster an derselben Stelle | ein Stil, viele Ausführungen: Ton, Abnutzung, Schnitt, Taschen und Geräte verschieden; Staub und Erde an Stiefeln und Waden |
| Einheimische | stehen frontal zum Betrachter wie auf einer Bühne | stehen mit dem Rücken zur Kamera, im Vordergrund vom Bildrand angeschnitten und leicht unscharf, ein Kind halb hinter der Mutter |
| Hauptfigur | in der Bildmitte, dramatisch beleuchtet, leuchtend roter Umhang | im linken Drittel, schräg von hinten, Umhang aus echtem, leicht verblichenem Stoff |

- **Echte Menschen** (Vorgabe). Personen sehen aus wie echte Menschen dieses Volkes, nicht wie heutige Menschen im Kostüm und nicht wie Figuren aus einem Spiel. Keine zwei Gesichter gleich, natürliche Unregelmäßigkeiten, Schweiß, Falten, getragene Kleidung.
- **Haare der Arkoniden** (Vorgabe). Alle Arkoniden haben weißes Haar, von schneeweiß über silberweiß bis sehr hellem Weißblond, nie golden, honigfarben, aschblond oder altersgrau. Auch die Augenbrauen sind hell. Der Generator macht sonst einen Teil der Gruppe blond. Die Frisuren stehen im Abschnitt „Arkoniden“.
- **Uniformen** (Vorgabe). Leute desselben Schiffs tragen denselben Stil, aber nie gleiche Stücke: dunkler und heller, verwaschen und neu, abgewetzte Knie und Ellbogen, eine kurze Jacke über dem Anzug, ein anderer Kragen, Geräte und Taschen an verschiedenen Stellen (siehe „Kleidung, Uniformen und Ausrüstung“). Wer über ein Feld gegangen ist, hat Staub und Grasflecken an den Stiefeln.

### Landschaft und Gebäude

- **Farben** (Erfahrung). In v07 ist die Wiese gleichmäßig sattgrün, die Wolken sind gemalte Ballen, die Berge scharf bis zum Horizont. In v10 ist das Gras ungleich grün und strohfarben und dort niedergetreten, wo Menschen stehen. Die Wolken sind unregelmäßig, der Himmel ist am Horizont blass und oben tiefer blau.
- **Dunst** (Vorgabe). Die Ferne wird blasser, bläulicher und kontrastärmer. Erst der Dunst macht Entfernung und Größe glaubhaft.
- **Auch klar und farbig** (Vorgabe). Nicht jedes Foto muss dunstig und matt sein. Klare Luft, gestochen scharfe Einzelheiten und kräftige, natürliche Farben sind erlaubt, wo Wetter und Ort sie hergeben, etwa ein sonniger Tag nach Regen (industry-06). Übersättigung und HDR bleiben ausgeschlossen.
- **Gebäude in Gebrauch** (Vorgabe). Gebäude der Zeit sind bewohnt und gepflegt, wie sie damals aussahen, nicht wie eine Ruine nach der Ausgrabung: Mauern verputzt und bemalt, Dach gedeckt, Rauch steigt auf, Menschen am Eingang. Der Generator macht aus alten Heiligtümern sonst Steinkreise und Ruinen.

### Raumschiffe am Boden

- **Fern und groß statt nah und klein** (Erfahrung). In v07 steht das Schiff direkt hinter den Personen, dunkel und gesättigt, mit Geschütztürmen so groß wie Häuser: Es wirkt wie ein Modell. In v10 steht es zwei Kilometer entfernt, blass und bläulich im Dunst, mit feinen, kleinen Einzelheiten, und ragt doch weit über Horizont und Hügel. Menschen bei den Landestützen wären Punkte.
- **Oberfläche trotz Ferne** (Erfahrung). Ein fernes Schiff gerät dem Generator zur glatten, synthetisch wirkenden Kugel mit breiter Krempe. Die Gürtel, Fensterreihen, Geräte und Geschütze aus „Kugelraumer: Oberfläche und Geräte“ müssen auch klein und im Dunst lesbar bleiben. Der Ringwulst ragt nur etwa ein Zehntel des Durchmessers heraus.
- **Maßstab über Personen** (Erfahrung). Sind Personen im Verhältnis zu bekannten Maßen zu groß, wirkt auch eine Luftaufnahme wie ein Diorama. In industry-10 waren die Maahks zehnmal zu groß für einen Schacht von 450 m. Deshalb wird aus Bildbreite und bekannter Größe ausgerechnet, wie viele Pixel eine Person haben darf: dort 4 bis 6 px. Das wird im Prompt genannt und am Ergebnis nachgemessen. Kleine Einzelheiten wie Fenster, Luken, Antennen, Wege und Fahrspuren geben zusätzlich Maßstab.

### Licht, Schatten und Spiegelungen

- **Eine Sonne, eine Richtung** (Vorgabe). In v07 ist alles gleichmäßig von vorn beleuchtet, Figuren werfen kaum Schatten. In v10 steht eine Sonne tief am Nachmittag links: Jede Figur wirft einen langen, gerichteten Schatten über das Gras, Gesichter liegen halb im Schatten, Rücken sind dunkler, harte Schatten bleiben ohne Aufhellung. Die Sonnenseite des Schiffs ist heller, die andere Seite und die Unterseite des Ringwulstes liegen im Schatten, der Ringwulst wirft Schatten auf die untere Halbkugel.
- **Metall spiegelt** (Vorgabe). Rümpfe aus Arkonstahl wirken wie Metall, nicht wie Beton: gerichtetes Licht, kleine harte Glanzpunkte, Spiegelungen der Sonne, von Explosionen, Strahlen und Nachbarschiffen auf der Hülle, Helligkeit, die über die Krümmung hin wechselt. Matte Flächen nur, wo das Material matt ist (schwarze Rümpfe, siehe Variante D).
- **Metall, nicht Chrom** (Erfahrung). Kugelraumer und Geräte geraten dem Generator leicht zur polierten Chromkugel, die die Umgebung wie ein Spiegel zeigt. Geholfen hat, gealtertes, eher mattes Metall ausdrücklich zu verlangen: Ruß, Schlieren, Hitzeverfärbung, Kratzer, ausgebesserte Platten, verschieden getönte Segmente. Dazu nur wenige, kleine Glanzpunkte (industry-03, industry-08).
- **Sonne im Bild** (Vorgabe). Eine Sonne im Bild ist eine kleine, helle Scheibe in ihrer echten Farbe, für Arkon gelbweiß, nicht ein großer roter Feuerball. In industry-04 wurde sie auf ein Achtel ihres Durchmessers verkleinert und gelb.
- **Rauch und Feuer** (Erfahrung). Der Generator setzt gern Rauch und Brände an beschädigte Schiffe, auch im Dock und im All. Statt Rauch austretendes Gas oder Dampf verlangen, wo die Szene das hergibt.

### Kugelform vermessen und prüfen

- **Der Generator hält keine Kugel** (Erfahrung). Kugelraumer geraten oval, als Ei oder mit flacher Ober- oder Unterseite, besonders groß im Vordergrund oder vom Bildrand angeschnitten. Auch eine geometrische Vorlage mit eingezeichneten Kreisen hilft nicht: In industry-07 v14 und v15 blieb das große Schiff bei Höhe zu Breite 1,47 bis 1,51. Eine gezeichnete Geometrievorlage zählt außerdem zu den gezeichneten Vorlagen.
- **Messen** (Vorgabe). Jeder Kugelraumer im Bild wird vermessen. Die Silhouette wird auf dem aufgehellten Bild von außen nach innen bestimmt: je Zeile der erste helle Punkt vom linken und rechten Rand eines engen Rahmens um das Schiff, je Spalte vom oberen und unteren. Ringwulst, Geschütze, Strahlen und Stützen werden ausgenommen. Dann wird eine Ellipse eingepasst. Höhe zu Breite muss zwischen 0,95 und 1,05 liegen, also höchstens 5 Prozent Abweichung vom Kreis.
- **Korrigieren** (Erfahrung). Was die Prüfung nicht besteht, wird nicht wieder und wieder neu erzeugt, sondern rechnerisch entzerrt: Die gemessene Silhouette wird radial auf den Zielkreis verzogen und nach außen weich in das unveränderte Bild übergeblendet. Eine Kugel, die der Bildrand anschneidet, wird zeilenweise vom sichtbaren Rand aus auf den Kreis gezogen, Reste außerhalb des Kreises werden mit dem Hintergrund übermalt. Danach wird neu gemessen. Ein Beispiel ist industry-07 v16: alle vier Kugeln mit Höhe zu Breite 0,98 bis 1,02. Die Skripte liegen im Auftragsordner der Galerie Großes Imperium 8000 v. u. Z. unter `geometry/` (`spheres.py` misst, `rwarp.py` und `rowwarp.py` entzerren, `circcheck.py` prüft gegen den Kreis).
- **Ringwulst** (Erfahrung). Nach dem Entzerren prüfen, ob der Ringwulst noch auf halber Höhe der Kugel liegt.

## Raumschiffe

### Welche Schiffsform in welches Bild

- **Die Schiffsform folgt dem Volk** (Vorgabe). Arkoniden und Terraner fliegen Kugelraumer, Springer und Überschwere Walzenraumer. Für jedes andere Volk wird die belegte Form recherchiert, bevor ein Schiff ins Bild kommt.
- **Kugelraumer nur, wenn die Szene sie braucht** (Vorgabe). Ein Kugelraumer ist kein Erkennungszeichen, das in jedes Bild gehört. Ein Stadtbild, eine Schulungshalle oder ein Markt kommen ohne Schiff aus.
- **Nur so viele, wie die Szene braucht** (Vorgabe). Wenige, gezielt gesetzte Schiffe statt eines Himmels oder Landefelds voller Kugeln. Kein Schiff wird als Füllung in den Hintergrund gestreut. Viele Schiffe sind richtig, wo die Menge das Motiv ist: eine Flotte, ein Verband, ein Werftenmeer.
- **Maßstab der Anlage beachten** (Erfahrung). Über einer Anlage von 100 km Breite ist auch ein 1.500-m-Schiff nur ein Punkt.

### Kugelraumer: Grundform

- **Kanon:** Kugel aus bläulich schimmerndem Arkonstahl mit Ringwulst am Äquator, darin die Impulstriebwerke (18 bei den klassischen Schiffen), gelandet auf zwölf teleskopierbaren Landestützen. Größenklassen von 60 m bis 1.500 m Durchmesser. Arkonidische und terranische Schiffe sind außen gleich.
- **Echte Kugel** (Erfahrung). Der Umriss ist ein Kreis, die untere Halbkugel so groß wie die obere. Häufigste Fehler: Glocke, Eichel, Ei, Kuppel auf einer Scheibe, abgeflachter Rumpf, Ring bei zwei Dritteln der Höhe.
- **Landestützen** (Erfahrung). Kräftige Teleskopstützen im Verhältnis zum Schiff. Keine dünnen Insektenbeine, und nicht so lang, dass das Schiff wie ein Wasserturm wirkt.
- **Schräg oder senkrecht** (Vorgabe). Die Stützen können schräg nach außen stehen oder senkrecht als Ring von Säulen.
- **Kugelform beim Ändern der Stützen** (Erfahrung). Wer die Stützen ändert, verliert leicht die Kugelform: Der Ring rutscht nach unten und die untere Halbkugel wird gestaucht. Im selben Auftrag die volle Kugel und den Ring auf halber Höhe ausdrücklich verlangen.
- **Blick von unten nahe der Schleuse** (Erfahrung). Steht die Kamera am Boden dicht unter dem Schiff, wird die untere Halbkugel zur flachen Schale und der Ring rutscht nach unten. Geholfen hat, die Lage von Kugelmittelpunkt, Ringwulst und unterem Pol im Auftrag in Pixeln anzugeben.
- **Vollständiger Kreis** (Vorgabe). Die Landestützen bilden einen vollständigen, gleichmäßigen Kreis. Auch die vorderen Stützen vor dem Rumpf sind zu sehen, nicht nur die seitlichen und hinteren.
- **Ansatzpunkte der Landestützen** (Vorgabe). Die Stützen setzen auf einem waagrechten Kreis der unteren Halbkugel an. Ihre Ansatzpunkte am Rumpf bilden im Bild eine Ellipse wie der Ringwulst, mit derselben Abflachung, nur kleiner und tiefer. Das gilt auch, während die Stützen beim Start eingezogen werden.
- **Vordere Stützen fehlen** (Erfahrung). In neuen Bildern fehlen die vorderen Stützen vor dem Rumpf fast immer, sodass der Kreis vorn offen bleibt. Im Auftrag ausdrücklich zwei Stützen vor dem Rumpf verlangen.
- **Schleuse** (Vorgabe). Die Bodenschleuse ist eckig mit leicht gerundeten Ecken. Davor liegt eine Energierampe oder eine feste Stahlrampe.
- **Größenklassen um 2040** (Kanon). 60 m Kaulquappe (Beiboot), 100 m STAATEN-Klasse, 200 m TERRA-Klasse, 800 m STARDUST-Klasse, 1.500 m IMPERIUMS-Klasse (TITAN, DRUSUS). Die 500-m-SOLAR-Klasse ist 2040 noch im Bau.

### Kugelraumer: Perspektive des Ringwulstes

Der Ringwulst liegt in der waagrechten Äquatorebene. Daraus folgt (Vorgabe, nachgemessen):

- Obere Kante, Außenrand und untere Kante des Ringwulstes sind im Bild Ellipsen mit demselben Mittelpunkt wie der Kugelumriss und derselben Abflachung.
- Die äußersten Punkte des Rings links und rechts liegen auf Höhe des Kugelmittelpunkts, nie darunter. Der Ring hängt nicht wie eine Hutkrempe.
- Die Abflachung entspricht der jedes anderen waagrechten Kreises im Bild, der aus derselben Höhe gesehen wird: Rand einer Werftgrube, runde Plattform, Schatten des Schiffs.
- **Blick von oben:** Die vordere Ringhälfte hängt in der Mitte nach unten durch. Man sieht die Oberseite des Rings. Unterseite und Triebwerke sind verdeckt.
- **Blick auf Äquatorhöhe:** Der Ring ist ein gerades waagrechtes Band.
- **Blick von unten:** Die vordere Ringhälfte wölbt sich in der Mitte nach oben. Man sieht die Unterseite mit den Triebwerken.
- Kein Schiff wird gekippt und kein Ring verbogen, um die Triebwerke zu zeigen.

Exakt gerechnete Vorlagen für fünf Kamerahöhen erzeugt `mkgeo.py` im Auftragsordner der Galerie Großes Imperium 2040. Sie dienen nur als Perspektivvorlage. Ihr Gradnetz und ihre glatte graue Oberfläche dürfen nicht ins Bild übernommen werden (Erfahrung: Das ist in mehreren Korrekturen passiert).

### Kugelraumer: Größe des Ringwulstes

Der Ringwulst sieht nicht bei jedem Schiff gleich aus (Vorgabe). Seine Höhe und seine Breite (wie weit er aus der Kugel ragt) werden unabhängig voneinander gewählt, jede zwischen einem Achtel und einem Drittel des Kugeldurchmessers. Zwischen den Bildern und zwischen verschiedenen Schiffsklassen wird bewusst variiert: schmale hohe Ringe, breite flache Ringe, kräftige Wülste. So unterscheiden sich die Kugelraumer deutlich voneinander. Schiffe derselben Klasse in einem Verband haben denselben Ring.

### Kugelraumer: Oberfläche und Geräte

Vorbild für die Machart der Kugelraumer ist die K-224-33 (`_artwork/kugelraumer-k-224-33.jpg`) (Vorgabe). Die anderen Raumschiffe, etwa die Walzenraumer, haben eine einigermaßen glatte Oberfläche, auf der zusätzliche Geräte sitzen (Vorgabe).

- **Vorbild K-224-33** (Vorgabe). Die K-224-33 liefert die Machart, nicht das Aussehen: den Aufbau der Kugel aus waagrechten, leicht abgestuften Gürteln, tiefe Gerätebuchten mit Klammern, Fensterlinien, Warnfelder, Rundluken und lackierte, leicht abgenutzte Panzerung. Jedes Schiff behält seinen eigenen Charakter: Farbe, Form des Ringwulstes, Triebwerke, Stützen und Alter. Es wird keine Kopie der K-224-33: kein blau-weiß segmentierter Ring als Standard, kein großes Schachbrett, kein Schriftzug, kein Emblem von ihr. Ein altes Schiff bleibt alt, ein Robotschiff bleibt dunkel und kalt, eine Yacht bleibt weiß und makellos.
- **Geordnete Gürtel** (Erfahrung). Ruhige, geschlossene, fein gefugte Plattengürtel wechseln sich mit wenigen besonderen Gürteln ab: ein oder zwei durchgehende Gürtel aus gleichmäßig gereihten Gerätebuchten, ein oder zwei Gürtel aus Fensterlinien, ein schmaler farbiger Gürtel, dazu einzelne große Luken als Akzent. Falsch sind Buchten, die verstreut im Rumpf sitzen: Sie wirken wie herausgefallene Ziegel.
- **Details nach Größe** (Vorgabe). Je größer das Schiff, desto kleiner und zahlreicher die Details. Ein großes Schiff darf nie wie ein vergrößertes kleines aussehen. Richtwerte:

  | Durchmesser | Gürtel | Details |
  |---|---|---|
  | 60 m | 4 bis 6 | wenige große Elemente, einzelne Fenster lesbar |
  | 100 m | 6 bis 7 | wie bei der K-224-33 |
  | 200 m | 8 bis 9 | Fenster als feine Punktreihen, Buchten etwa 1/25 des Durchmessers |
  | 500 m | etwa 12 | Fenster nur als dünne Lichtlinien, Buchten höchstens 1/40 |
  | 800 m | etwa 15 | Fenster als Lichtkörner, Buchten höchstens 1/60 |
  | 1.500 m | über 20, eher 30 | Fenster wie Lichtstaub, Hunderte winzige Buchten, höchstens 1/120 |

- **Buchten geraten zu groß** (Erfahrung). Bildgeneratoren machen die Gerätebuchten an Schiffen ab 500 m fast immer zu groß, das Schiff wirkt dann kleiner. Im Auftrag die Höhe des Buchtengürtels in Pixeln angeben.
- **Geräte auf der Haut** (Vorgabe). Zwischen und auf den Gürteln sitzen, moderat verteilt:
  - Applikationen, Schleusen und Hangartore
  - kleine Fensteröffnungen
  - Messgeräte, Sensorfelder, Ortungs- und Funkeinrichtungen
  - am oberen Pol eine Polkuppel und kleine Antennen
  - bei Kriegsschiffen Geschützkuppeln und Kanonen. Transformkanonen gibt es erst ab 2112 (Kanon) und nur in Bildern ab diesem Datum. In Bildern um 2040 sind es Impulskanonen (Vorgabe).
- **Aufgeschweißte Stahlplatten nur bei wirklich alten Schiffen** (Vorgabe), und nur, wenn die Szene es erfordert: ein Wrack, ein Schiff, das seit Jahrhunderten ohne Wartung fliegt, eine sichtbare Reparatur.
- **Dichte** (Vorgabe). Sie wird für jedes Schiff einzeln festgelegt, getrennt für Kugel und Ringwulst: von sparsam bis dicht besetzt. Auch der Ringwulst kann Geräte tragen. Alle Aufbauten bleiben klein im Verhältnis zum Rumpf, damit der Maßstab stimmt und der Umriss eine Kugel bleibt.
- **Weder Raster noch Flickwerk** (Erfahrung). Bildgeneratoren überziehen den Rumpf gern mit einem Gradnetz oder Fliesenraster. Wer stattdessen „unregelmäßige Panzerplatten“ verlangt, bekommt ein Flickwerk aus aufgeschweißten Stahlplatten. Beides ist falsch. Geholfen hat: ruhige, fein gefugte Plattengürtel verlangen und die besonderen Gürtel und Geräte einzeln nennen.
- **Abgrenzung** (Erfahrung). Gemeint sind erkennbare technische Geräte in der Formensprache der Welt. Nicht gemeint sind Noppen, Kügelchen und Pickel, die den Rumpf gleichmäßig überziehen, Antennenwälder und Gittermasten heutiger Bauart.
- **Größe der Geräte** (Erfahrung). Wer „mehr Geräte“ verlangt, bekommt sie leicht zu groß, und das Schiff wirkt kleiner. Die Größe im Auftrag am Schiffsdurchmesser festmachen, etwa: eine Geschützkuppel höchstens ein Fünfzigstel des Durchmessers.

### Kugelraumer: Triebwerke

- **Lage** (Kanon): im Ringwulst, Schub nach unten.
- **Form** (Vorgabe). Die Triebwerke müssen keine bloßen Löcher in der Unterseite sein. Sie können Zylinder oder ausgeformte Triebwerksgondeln sein, die aus dem Ringwulst herausragen, nach unten und auch nach oben.
- **Varianten** (Vorgabe). Die Triebwerke sehen nicht bei jedem Schiff gleich aus. Zwischen den Bildern und zwischen den Schiffsklassen wird bewusst variiert, keine Bauform wird zum Standard. Möglich sind unter anderem:
  - Triebwerke, die nur nach unten zeigen
  - ein Durchstich durch den Ringwulst von oben nach unten, sodass die Triebwerke nach oben und nach unten zeigen
  - mit sichtbarer Triebwerksöffnung oder ohne
  - ein Ring um die Triebwerksöffnung, ein doppelter oder ein dreifacher Ring
  - kompliziertere Elemente an den Triebwerksöffnungen
- **Mächtig, nicht dünn** (Vorgabe). Impulstriebwerke sind sehr mächtig und sehen so aus: groß und breit. Triebwerke, die den Ringwulst durchstoßen und oben und unten herausschauen, ragen nur wenig aus dem Wulst heraus und sind breite, gedrungene Körper mit triebwerksartigen Elementen, etwa Düsenkragen, Ringe, Kühlrippen oder Lamellen. Sie sind keine schlichten Zylinder.
- **Triebwerksgürtel ohne sichtbaren Wulst** (Vorgabe). Breite Triebwerke können so dicht stehen, dass sie den Gürtel um den Äquator allein bilden und kein Ringwulst als eigener Körper zu sehen ist. Das ist zulässig, aber nur in Ausnahmen, also sehr selten, und nicht die Regel. In der Regel bleibt der Ringwulst als Körper sichtbar, und die Triebwerke sitzen in ihm.
- **Dünne Stecken** (Erfahrung). In den ersten Bildern mit Durchstich gerieten die Triebwerke zu schmalen, schlichten Stiften, die weit aus dem Wulst ragten und wie durch den Ring gesteckte Stecken wirkten. Das Herausragen lässt sie besonders dünn wirken.
- **Eine erprobte Variante** (Erfahrung). Düsenringe mit eigenem dicken Kragen, die unten aus dem Ringwulst heraushängen, innen mit abgestuften kleineren Ringen. Bei einem großen Wulst (ein Viertel bis ein Drittel des Kugeldurchmessers hoch) passen sie gut und sind auch aus der Ferne und vom Boden aus zu sehen. Das ist eine Möglichkeit unter mehreren, nicht die Regel.
- **Sichtbarkeit** (Vorgabe). Ob man die Triebwerksöffnungen sieht, hängt vom Blickwinkel ab, siehe Perspektive. Herausragende Triebwerkskörper können auch von oben sichtbar sein, die Öffnungen an der Unterseite nicht.
- **Betrieb** (Vorgabe). Triebwerke laufen nur, wenn die Szene es verlangt: im Flug unter Schub, bei Start und Landung. Steht das Schiff am Boden, liegt es in der Werft oder ist es im Bau, sind sie aus: dunkle Öffnungen ohne Leuchten.
- **Start vom Boden** (Vorgabe). Ein startendes Schiff feuert mit langen Triebwerksstrahlen. Die Rauchwolke reicht bis zum Boden, dazu kann eine Staubwolke kommen, die sehr in die Breite geht. Im Vakuum gibt es keine Rauchfahnen.
- **Alarmstart** (Vorgabe). Der Alarmstart eines Großraumschiffs verwüstet das Startfeld: breite Feuersäulen, eine Abgas- und Staubwolke, die sich weit zur Seite und bis zur Kamera wälzt, aufgewirbelte Trümmer und Zerstörungen am Boden.
- **Alarmstart: rundum gleich stark** (Vorgabe). Die vorderen Triebwerke richten genauso viel Rauch und Schaden an wie die hinteren. Die Wolke steht auch vor dem Schiff und verdeckt die untere Hälfte der Kugel samt Landestützen und Schleuse. Zu sehen sind nur die obere Halbkugel, der Ringwulst und die Feuersäulen.
- **Aussehen im Betrieb** (Vorgabe). Die Farbe der Triebwerksstrahlen variiert zwischen den Bildern: mal blauweiß, mal rot, mal orange. Kein Raketenfeuer wie in den 1960ern.

### Walzenraumer der Springer

- **Kanon:** Torpedoform im Verhältnis etwa 5:1, von 400 × 80 m bis 1.500 × 300 m. Das Schiff ist die Heimat einer ganzen Sippe.
- **Gelandet** (Vorgabe). Ein Walzenraumer kann liegend gelandet sein oder stehend, dann mit senkrechten Landestützen auf vier Seiten. Das richtet sich nach der Szene.
- **Kein Ringwulst** (Vorgabe). Die Ladeluken sind klein im Verhältnis zum Schiff und alle gleich groß. Beim liegenden Schiff sind die Landestützen vorn und hinten vollständig und symmetrisch verteilt.
- **Erfahrung:** Rumpf ohne Rost als Flächenfarbe, Bug als glatte Kappe. Farbige Sippenstreifen am Rumpf funktionieren gut als Erkennungszeichen.

### Spindelschiffe der Topsider

- **Kanon** (Perrypedia, Risszeichnung PR 479): schlanker Zylinder von 300 m Länge und 18 m Dicke, in der Mitte eine Kommandokugel von 48 m Durchmesser, am Heck vier Flossen mit Triebwerken.
- **Gelandet** (Vorgabe, nicht belegt). Das Schiff steht aufrecht auf dem Heck.

### Ovale Passagierschiffe

Neben Kugelraumern gibt es zivile Passagierschiffe in Ei- oder Ovalform, etwa den Linienraumer am Raumflughafen Nevada Fields: ein aufrechtes Oval mit Aussichtsringen (Vorgabe, eigener Entwurf). Sie haben keinen Ringwulst und werden nicht zur Kugel. Zu den Landestützen gehört ein Landebein vorn hinter der Rampe.

### STARDUST (1971)

Die STARDUST der Mondlandung ist kein Kugelraumer, sondern ein waagrecht gelandeter Raketengleiter mit Deltaflügeln und T-Leitwerk (Kanon, nach Perrypedia).

### Kleinschiffe

- **Raumjäger und Drei-Mann-Zerstörer** (Kanon): pfeilförmige Kleinkampfschiffe.
- **Gazelle** (Kanon): diskusförmiger Fernaufklärer, Vorläufer der Space-Jet.
- **Kaulquappe** (Kanon): Kugelbeiboot von 60 m.
- **Shift** (Kanon): Flugpanzer mit Kettenlaufwerk. Wegen der Ketten wird er nur fliegend gezeigt (Vorgabe).

### Raumstationen und Forts

Im Vakuum stehen keine ungeschützten Personen auf Außendecks (Erfahrung). Personal zeigt man hinter der Scheibe einer Druckgalerie. Geschütze sind keine Türme mit Rohren wie auf einem Schlachtschiff des 20. Jahrhunderts.

## Völker

Für jede Figur gilt: Sie muss als Angehöriger ihres Volkes erkennbar sein, und zwei Figuren desselben Volkes sehen trotzdem nicht gleich aus. Bildgeneratoren erzeugen gern Drillinge (Erfahrung). Alter, Statur, Frisur und Kleidung variieren. Was für die Kleidung aller Völker gilt, steht im Abschnitt „Kleidung, Uniformen und Ausrüstung“.

**Geschlechter eins zu eins** (Vorgabe). Bei Humanoiden und bei allen anderen Völkern, bei denen es möglich ist, werden die Geschlechter im Verhältnis eins zu eins gemischt. Das gilt in jedem Bild mit mehreren Figuren, auch für Besatzungen, Arbeiter und Hintergrundfiguren. Bei Bildern mit nur einer Figur gilt es über die Galerie hinweg. Der Prompt nennt die Verteilung ausdrücklich. Ausgenommen sind Szenen mit festgelegten Personen (etwa Rhodan und Bull 1971) und Völker ohne erkennbare Geschlechter, etwa Roboter.

### Kleidung, Uniformen und Ausrüstung

Dieser Abschnitt gilt für alle Völker, solange Heiner Wolf für ein Volk oder ein Bild nichts anderes festlegt (Vorgabe). Die Angaben zur Kleidung bei den einzelnen Völkern weiter unten bleiben gültig und werden durch ihn ergänzt.

- **Futuristisch, nicht mittelalterlich** (Vorgabe). Kleidung ist die moderne Mode einer Hochtechnik-Zivilisation. Nicht jede Figur trägt Umhang, Robe oder Gewand. Kein Leder, keine Nieten, Schnallen und geschmiedeten Platten, keine Kettenhemden und Fellkragen. Eine Rüstung ist ein technischer Anzug, keine Ritterrüstung. Ein Umhang ist möglich, dann aber als ein Kleidungsstück unter mehreren im Bild und aufwendig gestaltet.
- **Titelbilder sind kein Maßstab für Modernität** (Vorgabe). Die recherchierten Titelbilder und Innenillustrationen sind oft nicht modern genug. Sie liefern Volk, Körper, Farbe und Grundform der Kleidung, aber nicht den Grad an Modernität: Eine Rüstung oder Uniform, die auf dem Titelbild altmodisch oder mittelalterlich wirkt, wird nicht so übernommen. Hier ist Vorsicht geboten. Im Zweifelsfall rückfragen, bevor ein Bild danach erzeugt wird.
- **Nicht nur Stoff** (Vorgabe). Eine Uniform oder Arbeitskleidung ist nie ein einfacher Anzug aus Stoff. Sie trägt Applikationen von zwei Arten:
  - modische: Kragenring, hoher Kragen, abgesetzte Flächen, Borten, Schließen, Lichtlinien, wechselnde Materialien
  - technische: eingelassene kleine Displays, Bedienfelder, Sensormodule, Statuslichter, Anschlüsse
- **Geräte am Körper** (Vorgabe). Technische Geräte aller Art sitzen an Uniform und Rüstung, am Armband, am Gürtel und am Bauchgurt, dazu an Kragen, Brust, Schulter und Rücken. Belegt sind für das Universum allgemein (Kanon, nach Perrypedia): am Kampfanzug Individualschirm-Generator, Deflektor, Antigrav, Strahlungsdetektor, Mikropositronik und Cybermed (PR 239, 247, 1320, 2927), am Handgelenk das Multifunktionsarmband mit Funk, Notruf, Ortung, Chronometer, Peilsender und Anzeigen (PR 1310, 2822). Dazu passen Translator, Energiezellen, Medoeinheit, Werkzeug- und Instrumententaschen. Verteilung und Aussehen sind frei entworfen.
- **Kleine Hologramme** (Vorgabe). Das eine oder andere kleine Hologramm gehört dazu: in die Kleidung eingearbeitet oder vom Armband projiziert, etwa handgroß. Nicht bei jeder Figur.
- **Technik an der Person** (Vorgabe). Auch die Personen selbst sind futuristisch: ein Ohrstück oder Kopfhörer, eine kleine Applikation am Hals, ein Implantat, ein Heads-up-Display vor dem Auge. Sparsam eingesetzt, bei einzelnen Figuren.
- **Ungleich verteilt** (Vorgabe). Geräte sitzen nicht spiegelbildlich und nicht gleichmäßig aufgereiht. Viele Elemente sind über den Körper verteilt, nur manchmal rechts und links gleich. Am Gürtel unterscheiden sie sich in der Größe um mindestens die Hälfte, drängen sich an einer Stelle und lassen an anderer ein Stück Gürtel leer. Ein Armband sitzt nur an einem Handgelenk.
- **Ein Stil, viele Ausführungen** (Vorgabe). Die Uniformen einer Flotte, eines Schiffs oder einer Gruppe haben einen gemeinsamen Stil, sind aber verschieden, auch innerhalb einer Gruppe: andere Farben je nach Aufgabe und Abteilung, andere Applikationen, andere Kombinationen (Jacke, Overall, Weste, mit und ohne Überwurf). Das kennt man von den Besatzungen anderer Universen, etwa der Enterprise. Wo eine Uniformfarbe belegt ist, etwa das Lindgrün der Solaren Flotte, bleibt sie die Grundfarbe, und die Unterschiede entstehen durch abgesetzte Flächen, Applikationen und Kombinationen.
- **Tönung und Abnutzung** (Vorgabe). Auch gleiche Uniformen haben verschiedene Tönungen und verschiedene Abnutzungsgrade: neu, verwaschen, ausgeblichen, abgerieben. Je nach Szene sind sie auch beschmutzt und sichtbar benutzt: in der Werft, im Hafen, nach einem Gefecht. Auf der Brücke und beim Empfang sind sie sauber.
- **Technische Leute** (Vorgabe). In Werften, Fabriken und Häfen trägt jeder seine eigene Arbeitskleidung in anderem Schnitt und anderer Farbe, wie man sie auf einer Werft hat: Arbeitsoverall (Blue Collar), orange Sicherheitsweste, Anzug mit gelben Warnstreifen, Geschirr mit Werkzeugtaschen, heller Mantel eines Planers, Hitzeschutz eines Schneiders. Das gilt für jedes Volk, auch für nichtmenschliche wie die Maahks. Der Schnitt folgt dem Körper des Volkes.
- **Berufskleidung zeigt den Beruf** (Vorgabe). Fachleute tragen die Geräte ihres Fachs, und zwar die der Zukunft: ein Arzt Sensorband, Scanner und Instrumententasche, kein Stethoskop. Eine Verwaltungsuniform darf streng sein, etwa schwarz mit hohem Kragen und weißen Borten.
- **Zivilkleidung** (Vorgabe). Leute auf der Straße tragen ausgefallene futuristische Kleidung: Metamaterialien, programmierbare Kleidung, dazu bei einzelnen ein Implantat oder ein Heads-up-Display.
- **Vorbild für die Ausrüstung** (Vorgabe): der Haluter der Probe E aus der Galerie Großes Imperium 8000 v. u. Z. (Auftragsordner, `probe-haluter-e.png`). Kantiger technischer Anzug in Anthrazit über geripptem Unteranzug, Halskrause mit eingelassenen Anzeigen und Bedienfeldern, Holo-Display auf einer Brustseite, Sensorkopf auf nur einer Schulter, breites digitales Armband mit kleiner Holo-Projektion an einem Handgelenk, Gürtel mit Schirmaggregat, Steuereinheit, zwei verschieden langen Energiezellen und Etui, darüber ein Bauchgurt mit Medomodul. Die Probe liefert die Machart, nicht das Aussehen für andere Völker.
- **„Rüstung“ wird mittelalterlich** (Erfahrung). Wer nur eine dunkle, segmentierte Rüstung verlangt, bekommt Schmiedeplatten mit Nieten. Geholfen hat, die Geräte einzeln mit ihrem Platz zu nennen, das Stichwort Cyberpunk zu geben und Nieten, Leder, Schnallen und geschmiedete Platten auszuschließen.
- **Geräte in einer Reihe** (Erfahrung). Bildgeneratoren reihen Gürtelgeräte gleichmäßig und gleich groß um die Mitte auf. Geholfen hat, für jedes Gerät Seite und Größe anzugeben und den Gürtel als vergrößerten Ausschnitt einzeln zu bearbeiten.
- **Einfarbig** (Erfahrung). Verlangte Farbflächen an einem dunklen Anzug gehen leicht verloren, der Anzug wird einfarbig. Farbe und Ort der Flächen im Auftrag nennen.

### Arkoniden

- **Kanon:** 1,70 bis 2,20 m, schlank und langgliedrig, schmaler langer Schädel, hohe Stirn, samtbraune Haut (kein Albino), weißes oder weißblondes Haar, rote oder rötliche Iris, kaum Bart. Der Adel trägt das Mehinda, eine bläulich-grünlich schimmernde Gesichtsbemalung.
- **Hautton „hell samtbraun“** (Vorgabe): ein warmer, leicht samtiger hellbrauner Ton, etwas brauner als bei hellhäutigen Mitteleuropäern, aber deutlich heller als bei Menschen aus Ägypten oder dem Mittelmeerraum. Nicht blass, nicht rosig, kein Albino, nicht stark sonnengebräunt. Im Auftrag: „light velvet-tan skin: light, warm, velvety beige-brown skin, slightly browner than fair Central European skin but clearly lighter than Egyptian or Mediterranean skin; not pale, not pink, not albino, not deeply tanned“. Die Perrypedia nennt samtbraune Haut (PR 1), später sind Arkoniden in Romanen und auf Titelbildern mal blass, mal goldbraun. Der helle Ton ist der Mittelweg. Er gilt für alle Arkoniden, auch für Atlan, mit einer Ausnahme:
  - **Zu dunkel geraten** (Erfahrung). Im Durchgang Variante E der Galerie Großes Imperium 8000 v. u. Z. stand im Auftrag nur „velvet-brown“. Die Arkoniden wurden dadurch zu dunkel. Deshalb wird immer der englische Wortlaut oben verwendet: etwas blasser, heller samtbraun.
  - **Ausnahme Adel und Oberschicht** (Vorgabe): Der Imperator, die Leute im Thronsaal und andere Adlige haben eine Spur hellere Haut, sehr schön und ebenmäßig, makellos gepflegt, aber weiterhin warm und nicht blass. Im Auftrag: „a shade lighter than light velvet-tan, flawless, very even and beautifully groomed skin, still warm, not pale, not pink, not albino“. Belegt ist, dass in Atlans Jugend vom Adel Blässe erwartet wurde, die Unterschicht gebräunt war und es Bleichcremes gab (Blauband 31, S. 113, nach Perrypedia). Atlan bleibt beim normalen Ton.
- **Frisuren** (Vorgabe). Die Farbe ist bei allen gleich: Weiß bis Weißblond. Die Frisuren sind verschieden. Für jede Gruppe werden sie passend zur Szene gemischt ausgesucht und im Auftrag je Person genannt.
  - **Frauen:** glattes langes Haar; schulterlanges glattes Haar; gewelltes Haar; hinten zusammengebunden; ein Dutt
  - **Männer:** kurzes Haar; schulterlanges Haar; alles dazwischen, glatt oder gewellt
- **Vorgabe für die Zeit des Robotregenten (um 2040):** überheblich und reich, nicht gesellig, mit abwesendem Blick. Sie beteiligen sich nicht an Handel und Arbeit und kommen in Fertigung, Bergbau und Werft nicht vor.
- **Mode (Vorgabe, zivile Kleidung ist nicht belegt):** eigene, mutige und extravagante Mode. Weite, vielschichtige Gewänder, skulpturale Kragen, Schleppen, schillernde Stoffe. Schlichte weiße Roben sind zu wenig.

### Naats

- **Kanon:** 3 m groß. Ein wanstiger Rumpf ruht auf zwei kurzen, säulenartigen Beinen. Lange kräftige Arme, großer haarloser Kugelkopf ohne Nase, drei Augen.
- **Vorbild für Gesicht und Haut** (Vorgabe): der Naat im weißen Raumanzug auf dem Titelbild von PERRY RHODAN NEO 34 „Die Ehre der Naats“. Das Titelbild von NEO 45 „Mutanten in Not“ ergänzt nur, was dort nicht zu sehen ist: unteres Ende des Mundes, Haut an Armen und Beinen. Beides ersetzt die schwarze Lederhaut und den breiten, dünnlippigen Mund der älteren Beschreibungen.
  - **Mund:** eine hohe, schmale, senkrechte Öffnung wie ein Spitzbogen. Die Spitze sitzt in der Gesichtsmitte, knapp unter den Augen, nach unten wird die Öffnung breiter. Der Spitzbogen ist unten offen: Der Rand besteht aus zwei hellen, wulstigen Säumen aus schmalen Falten, die von der Spitze nach unten auseinanderlaufen und über dem Hals auslaufen, ohne sich zu schließen. Kein unterer Rand, kein geschlossenes Oval. Innen ist es dunkel. Falten und schmale Schuppen laufen strahlenförmig vom Mund weg. Kein waagerechter Mund, keine Lippen, keine Zähne.
  - **Augen:** drei gleich große Augen in einem flachen Bogen über dem Mund, links, Mitte, rechts. Die beiden äußeren stehen auf gleicher Höhe, das mittlere genau eine Augenhöhe darüber, und die Augenvertiefung verläuft in einem leichten Bogen (Maß: Vorgabe). Keine schräge Linie, kein drittes Auge auf der Stirn, kein Dreieck. Mandelförmig, schmal, tief liegend, mit Augenweiß und blauvioletter Iris, darüber schwere, schuppige Brauenwülste. Der Blick ist streng.
  - **Keine Nase** und auch keine Nasenlöcher oder andere Öffnungen über dem Mund. Der Mund ist die einzige Öffnung im Gesicht. Keine Ohren, kein Kinn.
  - **Kopf im Profil:** Von der Seite sieht man ein ganzes Auge nahe der Kopfkante, das mittlere nur als schmalen Rest an der Stirnkante und das dritte gar nicht. Der Mund zeigt sich als zwei helle Wülste an der Gesichtsfront mit einem schmalen dunklen Spalt dazwischen, der über dem Hals ausläuft.
  - **Haut:** am ganzen Körper geschuppt, matt und hornig, mit dunklen Fugen. Am Kopf unregelmäßig, blattartig bis kieselförmig, an Armen und Beinen große, rissige Hornplatten, an Hals und Gelenken feiner und heller.
  - **Farbe:** olivbraun bis graubraun, um den Mund blassgrün, an Wangen, Schläfen und Armen leicht ocker. Nicht schwarz, nicht anthrazit, nicht grellgrün.
- **Körper** (Vorgabe):
  - sehr massig, wanstiger Rumpf mit deutlich vorgewölbtem Bauch, breite Schultern, sehr kurzer dicker Hals, kurze Säulenbeine
  - sehr große, geschuppte Hände mit dicken Fingern und stumpfen Nägeln
- **Kleidung, immer wieder anders** (Vorgabe). Naats tragen sehr verschiedene Kleidung, je nach Anlass, Aufgabe, Rang und Ort. Jede Szene bekommt ihre eigene Kleidung, und auch mehrere Naats im selben Bild sind verschieden gekleidet, außer bei einer Uniform. Sonst wird alles ein Einheitsbrei.
  - Die Kleidung auf der Referenztafel (dunkles, schweres Gewand, Geschirr aus gekreuzten Gurten und Metallplatten, Armmanschetten, breiter Gürtel) ist nur ein Beispiel. Verbindlich sind an der Tafel nur Körper, Gesicht und Haut.
  - Anregungen: Raumanzug, Flottenuniform, Kampfanzug, Arbeitskleidung im Hafen, Ausbilderkleidung, weite Stadtgewänder und Staubmäntel auf Naat, Festgewand, Amtstracht, leichte Kleidung, die Arme und Beine frei lässt. Auch Farben, Stoffe, Schnitt und Schmuck wechseln, nicht immer Schwarz und Braun mit Gurten.
  - Der Schnitt folgt dem Körper: wanstiger Rumpf, kurze Säulenbeine, lange Arme. Keine Menschenkleidung in Übergröße.
- **Haltung** (Vorgabe). Naats sind fähig, stolz und haben eine eigene Kultur. Sie sind keine Handlanger. Aus ihrer Sicht führen sie das Imperium, und das zeigt sich in Haltung und Ausdruck: aufrecht, ruhig, überlegen.
- **Häufige Fehler** (Erfahrung): waagerechter Mund mit Lippen, drittes Auge auf der Stirn, runde Glotzaugen, glatte schwarze Haut, angedeutete Nase oder Nasenlöcher, Ohren, nur zwei Augen, Gorilla- oder Affenhaltung, Tatzen statt Füßen, zu kurze Arme, zu lange Beine, nicht größer als die Menschen daneben, puppenhaftes Gesicht, in jedem Bild dasselbe Gurtgeschirr.
- **Augenreihe dreht nicht mit** (Erfahrung). Bei gedrehtem Kopf, etwa im Gespräch mit einer Figur daneben, malen Bildgeneratoren den Mund im Profil, die drei Augen aber wie von vorn auf die sichtbare Kopfseite, manchmal mit einem vierten Auge. Geholfen hat, den Kopf als vergrößerten Ausschnitt einzeln zu bearbeiten und mit weichem Rand zurückzusetzen.

### Springer (Mehandor)

- **Kanon:** rotes Haar, rote Bärte, oft zu Zöpfen geflochten, rosige Haut, kräftig. Patriarchen um 2 m. Galaktische Händler, die in Sippen auf ihren Schiffen leben.
- **Keine Fantasy-Zwerge** (Vorgabe). Springer sind meistens hochgewachsen. Keine gedrungenen Körper, keine mittelalterliche Tracht, keine Kettenhemden, Lederbeutel, Fellkragen und Goldketten.
- **Verschieden** (Vorgabe). Nicht alle Springer sehen gleich aus. Statur, Alter und Gesicht variieren. Die Haarfarbe ist meistens Rot, darf aber etwas variieren, etwa kupfern, rotblond, dunkelrot oder ergraut. Nicht jeder trägt Zöpfe, nicht jeder Mann einen Bart. Frauen und Kinder gehören zur Sippe.
- **Wild und verschieden** (Vorgabe). Haare und Bärte dürfen wild sein: abstehende Schöpfe, lange Bärte, widerspenstige Zöpfe. Zwei Springer im selben Bild unterscheiden sich stark in Frisur, Bart und Kleidung. Gleich geschnittene Sippenmäntel wirken wie eine Uniform.
- **Kleidung** (Vorgabe). Von der Borduniform bis zum weiten Gewand. Springer sind Händler und passen sich auch der Mode des Ortes an, an dem sie handeln. Bewährt haben sich moderne Sippenmäntel in den Farben der Sippe.

### Aras

- **Kanon:** um 2 m, hager, helle Haut, rote Augen, kahl, spitz zulaufender Schädel, bunte Berufsumhänge. Sie meiden Sonnenlicht.
- **Aussehen** (Vorgabe): Der Kopf ist ein langes, glattes Oval wie ein aufrechtes Ei, etwa anderthalbmal so hoch wie ein Menschenkopf. Oben schließt er in einer runden Kuppel, nicht in einer Spitze: kein Kegel, kein Grat. Diese Vorgabe geht hier dem „spitz zulaufenden Schädel“ des Kanons vor. Dazu die sehr dünne Gestalt wie in den bisherigen Bildern. **Keine spitzen Ohren.** Die Ohren sind klein, rund und anliegend. Aras sind keine Elfen und keine Vampire.

### Zaliter

- **Kanon:** rotbraune Haut, kupferfarbenes Haar, schlank und groß, keine roten Augen.
- **Erfahrung:** Die Haut gerät oft zu hell. Kleidung ist nicht belegt, bisher elegante Gewänder in Rot- und Kupfertönen.

### Überschwere

- **Kanon:** etwa so breit wie hoch, 1,60 m, grünliche Haut, kahler Schädel, rötlicher Vollbart.
- **Erfahrung:** geraten zu Orks oder zu gewöhnlichen dicken Menschen. Die grünliche Haut muss erkennbar sein.

### Haluter

- **Vorbild** (Vorgabe): der Haluter der Probe E aus der Galerie Großes Imperium 8000 v. u. Z. (Auftragsordner, `probe-haluter-e.png`) und die Haluter in iconic-04 derselben Galerie.
- **Größe und Körper:** etwa 3,5 m groß, fast doppelt so groß wie ein Arkonide, massiger, breiter Rumpf. Zwei kurze, säulenartige Beine mit großen Füßen. Vier Arme: Das obere Paar sitzt an den Schultern wie beim Menschen (Handlungsarme, Kanon). Das untere Paar setzt vorn an der Brust auf Herzhöhe an den Rippen an, nicht seitlich am Rumpf (Laufarme; Kanon ist der Ansatz an der Brust, die Herzhöhe ist Vorgabe).
- **Kopf:** halbkugelförmig, etwa einen Meter breit, ohne Hals direkt auf dem Rumpf. Die Haut ist grau bis graublau, ledrig und tief gefurcht. Drei rötliche Augen von 20 cm Durchmesser, auf Stielen ausfahrbar, mit Lamellenlidern (Kanon). Die Anordnung ist nicht belegt. Sie bilden ein Augenband: links, Mitte und rechts auf einer Linie, kein Dreieck, das mittlere nicht erhöht (Vorgabe). Sie leuchten nur schwach und fallen wenig auf. Der Mund ist breit und voller kegelförmiger Zähne.
- **Hände:** sechs Finger an jeder der vier Hände (Kanon), davon fünf Finger nebeneinander und ein Daumen (Vorgabe). Alle sechs sind zählbar. Die Hände sind im Verhältnis zum Arm normal groß.
- **Kampfanzug** (Vorgabe): anthrazit, aus glatten, kantigen Hartschalen, die nahtlos ineinandergreifen, darunter ein gerippter Unteranzug. Keine Nieten, kein Leder, keine Schnallen, keine Schläuche oder losen Kabel, keine mittelalterlichen Platten.
- **Halskrause** (Vorgabe): ein breiter Ring um den Kopfansatz mit eingelassenen Anzeigen, Tastfeldern und einer Lichtleiste.
- **Geräte** (Vorgabe): Die Geräte sind dicht gesetzt und nie symmetrisch, Hightech im Stil des Cyberpunk.
  - Auf einer Brustseite schwebt ein Holo-Display, auf der anderen sitzt ein eingelassenes Instrumentenfeld.
  - Auf einer Schulter sitzt ein schwenkbarer Sensorkopf, auf dem Rücken das Flug- und Antigravaggregat.
  - Jeder der vier Arme trägt ein anderes Gerät: ein breites digitales Armband mit kleiner Holo-Projektion, eine Datenmanschette, eine flache Scannerplatte, ein Medomodul.
- **Gürtel** (Vorgabe): breit, mit Modulen von deutlich verschiedener Größe und Form, unregelmäßig verteilt.
  - Links mehr Masse (Schirmprojektor, Gravitator), in der Mitte eine freie Strecke, rechts ein einzelnes großes Aggregat.
  - Zwei Energiezellen von verschiedener Länge.
  - Darüber ein schräger Bauchgurt, dessen Geräte zu einer Seite gedrängt sitzen.
- **Licht** (Vorgabe): Anzeigen und Lichtleisten in Bernstein und Cyan, klein und zahlreich, damit der Anzug lebendig wirkt. Kein flutendes Leuchten.

### Terraner des Solaren Imperiums

- **Kanon:** Menschen aller Volksgruppen der Erde. Die Uniform der Solaren Flotte ist eine lindgrüne Kombination aus Kunstfaser mit goldbesticktem Gürtel, Rangabzeichen sind Kometen auf den Schulterstücken.
- **Flottenuniform nur, wo die Szene sie braucht** (Vorgabe). Nicht alles ist Raumflotte, auch Techniker gehören nicht unbedingt dazu. In Fabriken, Werften und Häfen trägt man gemischte Arbeitskleidung: Blue Collar, White Collar oder Flightdeck-Dress. Zivilisten tragen Zivilkleidung.
- **Kreative Mode** (Vorgabe). Zivilkleidung ist nicht belegt und wird frei entworfen. Keine Mode des 20. oder 21. Jahrhunderts.
- **Besatzungen** (Vorgabe). Eine lockere Gruppe, kein Gleichschritt.
- **Uniformfarbe variiert** (Vorgabe). Die Uniformen haben nicht alle genau dieselbe Farbe, sondern sind Variationen von Lindgrün: mal etwas dunkler, mal matter, mal verwaschener, mal neuer, hier und da mit Rändern oder ausgeblichenen Stellen. So sieht eine Gruppe auch in Uniform etwas divers aus. Die Unterschiede sind deutlich zu sehen, damit nicht alles einheitlich lindgrün ist. Aber nicht übertreiben: Das ist die Solare Flotte, und alle sehen anständig aus.
- **Perry Rhodan** (Kanon): hochgewachsen, schlank bis hager, dunkelblond, graublaue Augen, kleine Narbe am rechten Nasenflügel, wirkt wie Ende dreißig.
- **Reginald Bull** (Kanon): untersetzt, rote Stoppelhaare.
- **Mondlandung 1971** (Vorgabe). Rhodan und Bull tragen verstaubte Mondanzüge ohne Helm und Tornister.

### Atlan, Thora, Crest

- **Atlan** (Kanon): 1,87 m, athletisch, weißblondes Haar knapp über schulterlang, rötliche Augen, markantes Gesicht. Beim Erwachen in der Tiefseekuppel sitzt er benommen auf der Liegenkante, ganze Figur, zerzaustes Haar, keine Denkerpose (Vorgabe).
- **Thora** (Kanon): hochgewachsen, goldrote Augen, langes weißblondes Haar, 2040 gealtert.
- **Crest** (Kanon): alter Wissenschaftler mit weißem Haar.

### Ilts (Mausbiber) und Gucky

- **Kanon:** etwa 1 m groß, rötlichbraunes Fell, spitze Schnauze mit schwarzer Spitze, ein Nagezahn, braune Augen, zierliche Hände, verdickter Unterleib, breiter platter Biberschwanz. Gucky trägt eine Uniform der Flotte in seiner Größe.
- **Gestalt** (Vorgabe). Schlank und klein, mit kleinem Kopf.
- **Der Zahn** (Vorgabe). Ein einziger Zahn: schmal und spitz, oben in der Mitte entspringend, etwas über die Unterlippe ragend. Keine unteren Zähne, kein breiter Zahn, kein Dreieck.
- **Ohren und Gesicht** (Vorgabe). Die Ohren sind rund und struppig wie auf dem Titelbild von Heft 2790, nicht katzenhaft. Das Gesicht ist rau, nicht knuffig und nicht pausbäckig.
- **Erfahrung:** Bildgeneratoren zeichnen fast immer zwei Zähne, einen in der Mitte geteilten oder einen breiten Zahn. Geholfen hat nur, den Kopfausschnitt zu vergrößern, darin allein die Zähne bearbeiten zu lassen und den Ausschnitt mit weichem Rand zurückzusetzen.

### Swoon

- **Kanon:** etwa 30 cm groß, aufrechte gelbe „Gurke“ ohne Hals, große vorquellende Augen, vier Arme mit feinen Fingern, zwei Beine. Mikrotechniker.
- **Erfahrung:** Auf einer Menschenhand geraten sie kleiner als 30 cm.
- **Banane und zwei Arme** (Erfahrung). Bildgeneratoren machen aus der „Gurke“ eine gebogene Banane und lassen zwei der vier Arme weg. Geholfen hat, einen geraden, gleichmäßig dicken Körper mit stumpfem Kopfende und ausdrücklich zwei Armpaare zu verlangen.

### Ferronen

Blaue Haut, dichtes kupferfarbenes Haar, vorgewölbte Stirn, kleine tiefliegende Augen, kleiner Mund, untersetzt, selten über 1,60 m (Kanon).

### Topsider

Aufrechte Echsen, 1,80 m, schwarzbraune Schuppen, Schwanz, sechs Finger (Kanon).

### Roboter

Kampfroboter sind humanoid und zweibeinig mit Waffenarmen (Kanon). Größe, Farbe und Kopfform sind nicht belegt. Vorgabe: glatte, fugenarme, dunkle Hüllen mit Sensorband statt Gesicht. Arbeitsroboter sind keine kleinen Untertassen (Erfahrung). Wo viele Roboter arbeiten, haben sie mehrere Bauformen (Vorgabe). Ein flacher Medoroboter geriet in einer Korrektur zu einem Mini-Kugelraumer mit Ringwulst (Erfahrung).

## Orte und Architektur

- **Trichterbau** (Kanon): Kelch auf schlankem Stiel, bis 1.000 m hoch, Technik im Stiel, Wohnräume und Terrassengärten innen im Kelch. Er ist das Erkennungszeichen arkonidischer Architektur, auch auf Kolonialwelten.
- **Kristallpalast** (Vorgabe, kein Bild belegt): ein großartiger Palast, der sich deutlich von allen anderen Trichterbauten abhebt, als kristallin funkelnder Trichter auf dem Hügel der Weisen.
- **Robotregent** (Vorgabe): kein Computer des 20. oder 21. Jahrhunderts, also keine Serverschränke, Bildschirmwände, Lämpchenfelder, Kabelbündel oder Platinenoptik. Eine gigantische Rechenmaschinerie, die unter einem deutlich sichtbaren roten Wabenschirm thront und das Imperium an Stelle der Arkoniden steuert. Die rote Farbe des Schirms ist gewählt. Belegt ist etwas anderes (Blauband 14, nach Perrypedia): Aus der Ferne wirkt der Schirm wie eine riesige blaue Blase, bei Lichteinfall werden silbern schimmernde zwölfeckige Waben sichtbar. Die Bilder bleiben bei Rot: rot leuchtende Wabenkanten und ein gleichmäßiger, durchscheinender roter Film in jeder Wabe.
- **Himmel über den Arkonwelten** (Vorgabe): ein normaler Himmel mit einer Sonne. Die Schwesterplaneten sind nur Lichtpunkte, keine Scheiben.
- **Industrie des Großen Imperiums** (Vorgabe, Aussehen nicht belegt): freie Rekonstruktionen, sehr futuristisch, vollautomatisch, mit Robotern und fast ohne Arkoniden. Etwas heruntergekommen, weil niemand wartet und überwacht. Wo Personal nötig ist, sind es andere Völker des Imperiums, vor allem Naats.
- **Terrania** (Vorgabe, Stadtbild 2040 kaum belegt): Hauptstadt in der ehemaligen Gobi am Goshun-See. Eine vertikale Stadt einer Antigrav-Zivilisation aus Stahl, Glas und Energiefeldern, mit Baumkronendächern und turmhohen Holo-Displays. Keine nach oben spitz zulaufenden Türme. Dazwischen schwebende Bauten in mehreren Formen (Kugel, Spindel, Kapseln, umgekehrte Kegel, Gartenblöcke), nicht viele gleich aussehende Plattformen.
- **Wanderer** (Vorgabe, weicht von der Lexikon-Zeichnung ab): viel realistischer als die Vorlage. Eine Halbkugel unter einer durchsichtigen Kuppel: die Landschaft auf der Schnittfläche, die untere Schale auf etwa drei Viertel abgeflacht, die Kuppel mittelhoch. Ein Kugelraumer daneben ist klein.
- **Weitere Schauplätze** (Kanon, Aussehen meist frei rekonstruiert): Venus als Dschungelwelt mit Sauriern, Stürmen und Sturzregen; Kolonien auf dem Mars und auf Jupitermonden; die junge Kolonie Plophos; Isan als Ruinenstadt nach dem Atomkrieg unter einem roten Riesenmond; Swoofon, die Welt der Swoon; die bewässerte Gobi um Terrania.
- **Farbwelt des Solaren Imperiums** (Vorgabe): mattes Arkonstahl-Grau der Rümpfe, Gobi-Ocker, Venus-Dschungelgrün.
- **Gebraucht heißt nicht rostig** (Erfahrung). Rost als Flächenfarbe macht aus einer Zukunftswelt heutige Schwerindustrie. Alter zeigt sich durch Abrieb, matte Stellen und verblasste Beschichtung.

### Industrielandschaft von Arkon III

Vorbild ist die Umgebung des Robotregenten im Bild „Der Robotregent unter dem Wabenschirm“ der Galerie Großes Imperium 2040 (Auftrag iconic-04d, ab Version 7). Belegt ist nur der Rahmen (Kanon, PR 39): kein natürlicher Fleck Oberfläche mehr, 25.000 Großwerften, Industrie, Werften und Raumhäfen reihen sich aneinander, der Untergrund ist kilometertief ausgehöhlt. Das Aussehen ist frei rekonstruiert (Vorgabe).

- **Lückenlos bebaut** (Vorgabe). Die Bauten stehen Wand an Wand bis zum Horizont, überlappen sich, sind gestapelt und überbrückt. Es gibt keine freie Ebene, keinen Platz und keine Straße im heutigen Sinn. Zwischen den Blöcken liegen nur schmale Schluchten und tiefe Gruben.
- **Gewachsen, ohne Plan** (Vorgabe). Bezirke mit verschiedenen Rastern und Richtungen stoßen aneinander: Ein Block läuft schräg, der nächste steht verdreht dagegen. Nichts ist in Ringen oder Strahlen um ein Zentrum geordnet, links und rechts sehen verschieden aus. Die Landschaft darf verwirren.
- **Viele Bauformen** (Vorgabe). Kaum zwei Nachbarn sind gleich. Im Bild erprobt:
  - Werftgruben, tief in den Boden geschnitten, mit senkrechten Wänden und Arbeitslichtern in der Tiefe. Darin Kugelrümpfe in verschiedenen Baustadien: nur das Rippengerüst aus Meridianen und Breitenkreisen, halb beplankt, fast fertig mit Ringwulst.
  - kantige, flache Hallen mit Stufen, Aufsätzen und schweren Rahmen an den Kanten, dazwischen einzelne Tonnendächer
  - Gruppen stehender Zylinder als Speicher, dicht an dicht
  - Gießereien und Schmelzen als gestufte Blöcke, Pyramiden und Kegelstümpfe mit glühenden Öffnungen
  - runde Kühlfelder mit strahlenförmigen Lamellen um eine Nabe
  - breite Trichter als Luftaufbereiter
  - Gitterkuppeln und geschlossene Kuppeln
  - schlanke Türme und Pylone, nur in der Ferne und nur als Silhouette
- **Höhe** (Vorgabe). Eine niedrige bis mittelhohe, bewegte Silhouette, in der einzelne Bauten ihre Nachbarn überragen. Kein Bau überragt das Hauptmotiv des Bildes.
- **Farbe und Material** (Vorgabe). Stahlgrau, Graphit und Graubraun, dazu verblasster Lack in Ocker, Blaugrün und Oxidgrün und einzelne orange Flächen. Matt, staubig und fleckig, mit Abrieb und Schmutzfahnen. Neues steht neben Altem, einzelne Werften liegen dunkel und verlassen. Kein Rost als Flächenfarbe.
- **Licht** (Vorgabe). Kleine warme Lichtpunkte und glühende Öffnungen der Schmelzen. Keine Leuchtreklame, keine Schrift, keine bemalten Markierungen.
- **Luft** (Vorgabe). Die Luft ist verschmutzt. Der Vordergrund ist scharf und kontrastreich, nach hinten versinken die Bauten stufenweise in gelbbraunem Dunst, die fernen Bezirke sind nur blasse Silhouetten, und der Horizont löst sich im Smog auf. Aus Schmelzen und Schächten steigen dünne Dampffahnen. Der Himmel ist milchig und zum Horizont schmutzig gelbgrau.
- **Zukunft, nicht heutige Industrie** (Erfahrung). Im ersten Entwurf geriet die Umgebung zu einer heutigen Raffinerie: Rohrbrücken, Fachwerkträger, gelbe Geländer, Treppen und Laufstege, kleine Fahrzeuge, Bodenmarkierungen, die wie Schrift aussehen. Das alles wird im Auftrag ausdrücklich ausgeschlossen.
- **Nicht zu aufgeräumt** (Erfahrung). Wer nur „futuristisch“ und „flach“ verlangt, bekommt eine saubere, leere Modellstadt mit gleichen Hallen, symmetrisch um das Hauptmotiv gelegt. Geholfen hat, Dichte, Vielfalt, Unordnung und Abnutzung einzeln zu verlangen und ein früheres, reicheres Bild als Vorlage für den Detailgrad mitzugeben. In Variante E ist das nur erlaubt, wenn dieses Bild selbst ein Foto im Sinne der Variante E ist.
- **Fotostil** (Erfahrung). Erst „realistisches Luftfoto“ mit Dunst, Tiefenstaffelung und Luftverschmutzung hat den Illustrationslook beseitigt.
- **Der Robotregent in dieser Landschaft** (Vorgabe). Er wurde in die bestehende Werftwelt hineingebaut. Die Industrie hält keinen Abstand und richtet sich nicht nach ihm, sie läuft bis an die Fußlinie des Wabenschirms. Unter dem Schirm umgibt ein gepflasterter Stahlplatz die Rechenanlagen, die zum Rand hin in niedrigen Stufen auslaufen. Die Sonne steht nicht im Bild.

## Zeit und Motivwahl

- **Um 2040 gibt es noch nicht** (Kanon): Linearantrieb (ab 2102), Transformkanone, Paratronschirm, Schiffe mit 2.500 m, NATHAN und den Großausbau Lunas, Imperium-Alpha, die USO (2115), die Solare Residenz, Metagrav. Ertruser und Epsaler sind noch keine Riesen. Auf Siga sind die ältesten kleinwüchsigen Kinder etwa 22 Jahre alt.
- **Abgelehnte Motive** (Vorgabe): Port Venus und das Duell im Erdmuseum, die Venusfestung, Hellgate, die DRUSUS, die Raumakademie mit Hypnoschulung.

## Offene Punkte

- Schiffsformen weiterer Völker (Aras, Posbis und andere) sind hier noch nicht beschrieben.
- Zivile Kleidung von Zalitern, Überschweren und Aras über die Berufsumhänge hinaus ist nicht belegt.
- Für die Posbis fehlt ein eigener Abschnitt.

## Änderungen

- 2026-12-18: erste Fassung aus der Galerie Großes Imperium 2040.
- 2026-12-18: zweite Fassung, ergänzt aus der Galerie Solares Imperium 2040: Landestützen, Schleuse, Start, Triebwerksfarben, Walzenraumer, ovale Passagierschiffe, STARDUST, Kleinschiffe, Größenklassen, Terraner, Ilts, Swoon, Ferronen, Topsider, Terrania, Wanderer, Zeit und Motivwahl.
- 2026-12-18: aus der Verfeinerung von typical-08 (Ankunft auf Aralon) der Galerie Großes Imperium 2040: persönliche Fahrzeuge, Landestützen schräg oder senkrecht, Kugelform beim Ändern der Stützen, wilde und verschiedene Springer.
- 2026-12-18: Triebwerke der Kugelraumer: Varianten und eine erprobte Variante, aus dem Testbild des Kugelraumers und typical-08 v07 der Galerie Großes Imperium 2040.
- 2026-12-18: Triebwerke mit Durchstich: mächtig und breit, nur wenig herausragend, mit triebwerksartigen Elementen (aus iconic-10, typical-12, industry-08 der Galerie Großes Imperium 2040).
- 2026-12-18: Oberfläche der Raumschiffe neu gefasst: glatte Haut mit Geräten, aufgeschweißte Stahlplatten nur bei wirklich alten Schiffen (aus der Anpassung der Galerie Großes Imperium 2040 an den Leitfaden).
- 2026-12-18: Triebwerksgürtel ohne sichtbaren Wulst: zulässig, aber sehr selten (aus iconic-10 v05 und typical-12 v04 der Galerie Großes Imperium 2040).
- 2026-12-19: Völker: Geschlechter eins zu eins gemischt, wo es möglich ist.
- 2026-12-19: Ansatzpunkte der Landestützen, fehlende vordere Stützen, Alarmstart, Größe der Geräte am Schiffsdurchmesser (aus iconic-06 und iconic-10 der Galerie Großes Imperium 2040).
- 2026-12-19: Spindelschiffe der Topsider (aus typical-03 der Galerie Großes Imperium 2040), Körperform und Arme der Swoon (aus dem ersetzten Motiv „Die Mikrowerkstätten von Swoofon“ derselben Galerie).
- 2026-12-19: Alarmstart rundum gleich stark, untere Kugelhälfte in der Wolke (aus iconic-06 v10 der Galerie Großes Imperium 2040).
- 2026-12-19: dritte Fassung, Oberfläche der Kugelraumer neu gefasst: Vorbild K-224-33, geordnete Gürtel, Details nach Größe; ersetzt die Regel „Glatte Haut, keine Stahlplatten“ (aus der Serie k224b der Galerie Großes Imperium 2040, 18 Bilder). Der offene Punkt zu den noch nicht erprobten Regeln ist erledigt.
- 2026-12-19: vierte Fassung, Aussehen der Naats neu gefasst: senkrechter Spitzbogenmund, drei Augen im flachen Bogen, geschuppte olivbraune Haut, wanstiger Rumpf auf kurzen Säulenbeinen, keine Nase und keine Öffnungen über dem Mund (Vorbild Titelbild NEO 34, ergänzt durch NEO 45), Kleidung je nach Anlass und Szene verschieden.
- 2026-12-25: Naats: Augenreihe dreht bei gedrehtem Kopf nicht mit, Mund unten offen statt „endet gerundet“, Kopf im Profil (aus industry-06 und industry-03 der Galerie Großes Imperium 2040); Kugelraumer: flache untere Halbkugel bei Blick von unten nahe der Schleuse (aus industry-03 derselben Galerie).
- 2026-12-25: Aras: Kopf als langes, oben rundes Oval statt spitz zulaufend (aus typical-08 der Galerie Großes Imperium 2040).
- 2026-12-26: neuer Abschnitt „Kleidung, Uniformen und Ausrüstung“ für alle Völker: futuristisch statt mittelalterlich, Titelbilder kein Maßstab für Modernität (im Zweifelsfall rückfragen), modische und technische Applikationen, Geräte an Anzug, Armband, Gürtel und Bauchgurt, kleine Hologramme, ein Stil in vielen Ausführungen, Tönung und Abnutzung, Arbeitskleidung technischer Leute (aus den Haluter-Proben A bis E, iconic-04, industry-02 und industry-09 der Galerie Großes Imperium 8000 v. u. Z., aus typical-08 der Galerie Großes Imperium 2040 und aus der Galerie Solares Imperium 2040).
- 2026-12-26: Industrielandschaft von Arkon III als eigener Abschnitt (aus iconic-04d „Der Robotregent unter dem Wabenschirm“ der Galerie Großes Imperium 2040); Robotregent: belegte Farbe des Wabenschirms nach Blauband 14 ergänzt, Rot bleibt Vorgabe.
- 2026-12-27: neuer Abschnitt „Haluter“: Körper, Kopf, sechsfingrige Hände, Kampfanzug, Halskrause, unsymmetrisch gesetzte Geräte, Gürtel und Licht nach Probe E (aus den Haluter-Proben und iconic-04 der Galerie Großes Imperium 8000 v. u. Z.).
- 2026-12-27: neue Variante D „Fotografie im All“ für Szenen im freien Weltraum: Sonnen wie gefilterte SDO-Aufnahmen, schwarzer Himmel, Licht nur von den Sonnen mit schwacher Aufhellung aus Kamerarichtung, schwarze Rümpfe wie die Kachelseite von Starship, Strahlen, Schirme und Explosionen im Vakuum (aus iconic-03 v08 bis v10 der Galerie Großes Imperium 8000 v. u. Z.).
- 2026-12-28: neue Variante E „Fotorealismus“ für Szenen am Boden und in Räumen: nur Fotografien als Vorlagen, neu erzeugen statt übermalen, Kamera im Prompt, echte Menschen, weißes Haar aller Arkoniden, Landschaft mit Dunst, Gebäude in Gebrauch, Schiff fern und groß, eine Lichtrichtung, Metall spiegelt, Kugelform vermessen und rechnerisch korrigieren (aus iconic-02 v07 bis v10, industry-04 v08 bis v11 und industry-07 v11 bis v16 der Galerie Großes Imperium 8000 v. u. Z.).
- 2026-12-28: Variante E ergänzt:
  - jede Eigenschaft einzeln benennen, mit Recherche vorab, bei Mengen die Tätigkeiten jeder Gruppe, bei Gesichtern die Merkmale jeder Person, ebenso für alle anderen Bereiche
  - jedes Element auf Gebrauchsspuren und kleine Fehler durchgehen
  - klare, farbige Fotos erlaubt
  - Metall statt Chrom
  - Maßstab über die Pixelgröße von Personen

  Aus dem Durchgang aller 26 Motive in Variante E der Galerie Großes Imperium 8000 v. u. Z.
- 2026-12-28: Arkoniden: Hautton „hell samtbraun“ (light velvet-tan) als Vorgabe für alle Arkoniden, auch Atlan, heller als bisher, Mittelweg zwischen samtbraun (PR 1) und blass (nach Recherche in der Perrypedia).
- 2026-12-28: Haluter: Augenband statt Dreieck, schwach leuchtend; unteres Armpaar vorn an der Brust auf Herzhöhe (nach Perrypedia, Haluter); Hände fünf Finger und Daumen in normaler Größe (aus iconic-04 v13 der Galerie Großes Imperium 8000 v. u. Z.).
- 2026-12-28: Arkoniden: Frisuren für Frauen und Männer, je Gruppe gemischt ausgesucht; „velvet-brown“ gerät zu dunkel (aus der Nachbesserung der Galerie Großes Imperium 8000 v. u. Z.).
- 2026-12-28: Arkoniden: Ausnahme für Adel und Oberschicht (Imperator, Thronsaal): eine Spur heller als hell samtbraun, sehr schön und ebenmäßig (Blauband 31, nach Perrypedia).
- 2026-12-29: Naats: äußere Augen auf gleicher Höhe, das mittlere genau eine Augenhöhe darüber, Augenvertiefung in leichtem Bogen (aus life-10 der Galerie Großes Imperium 8000 v. u. Z.).
- 2026-12-29: Variante D entsteht nur aus der Beschreibung, ohne eigenes Vorbildbild; iconic-03 v10 ist nicht mehr Vorbild, Vorlagen nur echte Fotos (ref-astro).
