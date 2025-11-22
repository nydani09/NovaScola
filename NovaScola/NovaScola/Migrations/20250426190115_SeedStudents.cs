using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NovaScola.Migrations
{
    /// <inheritdoc />
    public partial class SeedStudents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Adress",
                table: "Students",
                newName: "Address");

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "id", "Address", "Email", "Gender", "Name", "attendClass", "phoneNumber" },
                values: new object[,]
                {
                    { 1, "Budapest, Petőfi utca 12.", "kiss.bence1@iskola.hu", 1, "Kiss Bence", 1, "+36201234567" },
                    { 2, "Debrecen, Kossuth tér 5.", "nagy.anna1@iskola.hu", 2, "Nagy Anna", 1, "+36302345678" },
                    { 3, "Szeged, Arany János utca 7.", "toth.gabor1@iskola.hu", 1, "Tóth Gábor", 1, "+36703456789" },
                    { 4, "Pécs, Ady Endre út 3.", "szabo.luca1@iskola.hu", 2, "Szabó Luca", 1, "+36304567890" },
                    { 5, "Győr, Béke tér 8.", "horvath.mate1@iskola.hu", 1, "Horváth Máté", 1, "+36205678901" },
                    { 6, "Miskolc, Petőfi utca 15.", "varga.zsofia2@iskola.hu", 2, "Varga Zsófia", 2, "+36306789012" },
                    { 7, "Nyíregyháza, Kossuth tér 9.", "molnar.david2@iskola.hu", 1, "Molnár Dávid", 2, "+36207890123" },
                    { 8, "Budapest, Arany János utca 22.", "farkas.emma2@iskola.hu", 2, "Farkas Emma", 2, "+36308901234" },
                    { 9, "Debrecen, Ady Endre út 17.", "kovacs.balint2@iskola.hu", 1, "Kovács Bálint", 2, "+36209012345" },
                    { 10, "Szeged, Béke tér 4.", "takacs.dora2@iskola.hu", 2, "Takács Dóra", 2, "+36300123456" },
                    { 11, "Pécs, Petőfi utca 31.", "juhasz.peter3@iskola.hu", 1, "Juhász Péter", 3, "+36201234567" },
                    { 12, "Győr, Kossuth tér 12.", "meszaros.reka3@iskola.hu", 2, "Mészáros Réka", 3, "+36302345678" },
                    { 13, "Miskolc, Arany János utca 5.", "papp.tamas3@iskola.hu", 1, "Papp Tamás", 3, "+36703456789" },
                    { 14, "Nyíregyháza, Ady Endre út 8.", "fekete.fanni3@iskola.hu", 2, "Fekete Fanni", 3, "+36304567890" },
                    { 15, "Budapest, Béke tér 19.", "balogh.levente3@iskola.hu", 1, "Balogh Levente", 3, "+36205678901" },
                    { 16, "Debrecen, Petőfi utca 42.", "gal.boglarka4@iskola.hu", 2, "Gál Boglárka", 4, "+36306789012" },
                    { 17, "Szeged, Kossuth tér 7.", "simon.zoltan4@iskola.hu", 1, "Simon Zoltán", 4, "+36207890123" },
                    { 18, "Pécs, Arany János utca 14.", "racz.eszter4@iskola.hu", 2, "Rácz Eszter", 4, "+36308901234" },
                    { 19, "Győr, Ady Endre út 21.", "olah.gergo4@iskola.hu", 1, "Oláh Gergő", 4, "+36209012345" },
                    { 20, "Miskolc, Béke tér 3.", "biro.lilla4@iskola.hu", 2, "Bíró Lilla", 4, "+36300123456" },
					{ 21, "Ráctamásii utca 56., H-9757 szerbszékváros", "dr..k..olah.borbala@iskola.hu", 1, "Dr. K. Oláh Borbála", 1, "066/2875114" },
					{ 22, "Győri utca 232., H-9241 hetvenvár", "pappne.dr..kiss.terez.ilona@iskola.hu", 1, "Pappné Dr. Kiss Teréz Ilona", 1, "061/5489935" },
					{ 23, "Háthidai utca 79., H-4127 Szombathely", "pal.laszlóne.kovacs.julianna@iskola.hu", 2, "Pál Lászlóné Kovács Julianna", 1, "0644/0291081" },
					{ 24, "Székesfehérvári tér 122., H-8037 vára", "dr..j..olah.attila@iskola.hu", 2, "Dr. J. Oláh Attila", 1, "068/6772946" },
					{ 25, "Apátii utca 5., H-5783 Cegléd", "fabian.zsolt.sandor@iskola.hu", 2, "Fábián Zsolt Sándor", 1, "+36691374531" },
					{ 26, "Veszprémi utca 125., H-6601 mártonvárad", "dr..fabian.z..andrea@iskola.hu", 1, "Dr. Fábián Z. Andrea", 1, "07/9072864" },
					{ 27, "Nyíregyházai utca 238., H-1032 nagymindszentberény", "meszaros.a..krisztina@iskola.hu", 2, "Mészáros A. Krisztina", 1, "0636/9384038" },
					{ 28, "Szombathelyi utca 143., H-3641 dunahetvenvég", "e..kocsis.margit@iskola.hu", 1, "E. Kocsis Margit", 1, "97/7580551" },
					{ 29, "Pilistóti utca 44., H-4056 drávamártonháza", "dr..horvath.e..anna@iskola.hu", 2, "Dr. Horváth É. Anna", 1, "0614/8782788" },
					{ 30, "Dunaújvárosi utca 119., H-9765 némettapolcakövesd", "prof..dr..olah.dorina@iskola.hu", 2, "Prof. Dr. Oláh Dorina", 1, "+36797024466" },
					{ 31, "Petőfi sándor utca 37., H-7800 nagynémeti", "nagy.borbely.tamas@iskola.hu", 1, "Nagy Borbély Tamás", 2, "(76)/9382085" },
					{ 32, "Petőfi sándor utca 142., H-7537 balatonmindszentfalva", "balint.tóth.sandor@iskola.hu", 1, "Bálint Tóth Sándor", 2, "(06)/5956585" },
					{ 33, "Székesfehérvári utca 154., H-3179 hetvenhida", "s..balogh.alex@iskola.hu", 2, "S. Balogh Alex", 2, "78/7871830" },
					{ 34, "Budaszéki utca 125., H-3690 nyékmártonvég", "kiss.istvan.bence@iskola.hu", 1, "Kiss István Bence", 2, "064/5425998" },
					{ 35, "Kaposvári út 100., H-9123 hajdúkövesd", "szabóne.racz.dorina@iskola.hu", 1, "Szabóné Rácz Dorina", 2, "061/1815586" },
					{ 36, "Hajdútamásii út 11., H-3956 fürdőharaszti", "dr..tóthne.peter.maria@iskola.hu", 2, "Dr. Tóthné Péter Mária", 2, "062/6791134" },
					{ 37, "Magyargyörgyi utca 52., H-3142 fürdőfa", "farkasne.dr..simon.erzsebet@iskola.hu", 1, "Farkasné Dr. Simon Erzsébet", 2, "060/0775792" },
					{ 38, "Hídházai utca 90., H-3937 törökhídváros", "molnar.melinda@iskola.hu", 2, "Molnár Melinda", 2, "0625/6623321" },
					{ 39, "Nyírháti utca 52., H-1080 mindszentvár", "jónas.a..eva@iskola.hu", 2, "Jónás A. Éva", 2, "062/0152001" },
					{ 40, "Mátratamásii út 90., H-9822 Miskolc", "dr..kelemen.barnabas.bela@iskola.hu", 1, "Dr. Kelemen Barnabás Béla", 2, "0663/3616966" },
					{ 41, "Szigetszentmiklósi utca 227., H-5444 Kecskemét", "dr..tóth.z..zoltan@iskola.hu", 1, "Dr. Tóth Z. Zoltán", 3, "+36948916647" },
					{ 42, "Ceglédi út 129., H-6830 Érd", "dr..hegedűsne.pap.andrea@iskola.hu", 1, "Dr. Hegedűsné Pap Andrea", 3, "0646/2428198" },
					{ 43, "Tamásifalvai út 119., H-1546 Hódmezővásárhely", "dr..pinter.nagy.tamas@iskola.hu", 2, "Dr. Pintér Nagy Tamás", 3, "(06)46/4435426" },
					{ 44, "Magyartamásii utca 183., H-2390 szentmindszentváros", "nagy.ferencne.szabó.ilona@iskola.hu", 2, "Nagy Ferencné Szabó Ilona", 3, "064/0306124" },
					{ 45, "Szolnoki utca 47., H-7487 szerbtamásinémeti", "horvath.csaba.gabor@iskola.hu", 1, "Horváth Csaba Gábor", 3, "069/9430215" },
					{ 46, "Kossuth út 92., H-6848 Miskolc", "sarközi.janosne@iskola.hu", 1, "Sárközi Jánosné", 3, "(06)76/8768761" },
					{ 47, "Kaposvári út 167., H-2048 székháza", "dr..j..barna.jazmin@iskola.hu", 2, "Dr. J. Barna Jázmin", 3, "061/7982653" },
					{ 48, "Szabadság utca 70., H-1679 mátraligetvég", "nagy.m..valeria@iskola.hu", 1, "Nagy M. Valéria", 3, "+36637602911" },
					{ 49, "Kecskeméti utca 15., H-3004 nagyszékharaszti", "varga.orsolya@iskola.hu", 1, "Varga Orsolya", 3, "(06)53/9662737" },
					{ 50, "Szerbtóti utca 75., H-3954 Szolnok", "bogdan.janos.norbert@iskola.hu", 2, "Bogdán János Norbert", 3, "77/1787699" },
					{ 51, "Béke utca 57., H-5898 bácsligetnémeti", "szilagyi.laszló@iskola.hu", 2, "Szilágyi László", 4, "+36895242880" },
					{ 52, "Petőfi utca 143., H-5790 nagytótfalva", "fekete.szilard.györgy@iskola.hu", 2, "Fekete Szilárd György", 4, "+36756182578" },
					{ 53, "Nyíregyházai utca 122., H-8002 székkőrös", "horvath.szabó.viktória@iskola.hu", 2, "Horváth Szabó Viktória", 4, "+36203862489" },
					{ 54, "Petőfi utca 181., H-6925 Békéscsaba", "tóth.m..tamas@iskola.hu", 2, "Tóth M. Tamás", 4, "21/4885789" },
					{ 55, "Szigetszentmiklósi utca 122., H-7540 ráctapolcaháza", "kelemen.zita.julianna@iskola.hu", 2, "Kelemen Zita Julianna", 4, "67/1826972" },
					{ 56, "Váci utca 170., H-3358 tamásiháza", "bogdanne.szabó.rózsa@iskola.hu", 2, "Bogdánné Szabó Rózsa", 4, "(24)/5498967" },
					{ 57, "Bajai utca 224., H-7737 Baja", "szabó.milanne.tóth.katalin@iskola.hu", 1, "Szabó Milánné Tóth Katalin", 4, "067/9265635" },
					{ 58, "Magyartóti utca 175., H-3372 tamásibánya", "dr..balazs.varga.kornel@iskola.hu", 1, "Dr. Balázs Varga Kornél", 4, "+36778534922" },
					{ 59, "Györgyapátii utca 225., H-2950 magyartótkövesd", "szabó.orosz.istvan@iskola.hu", 2, "Szabó Orosz István", 4, "02/1955751" },
					{ 60, "Tamásifalui utca 183., H-6760 hátvég", "dr..nemeth.greta.maria@iskola.hu", 2, "Dr. Németh Gréta Mária", 4, "067/3575940" },
					{ 61, "Györgykőrösi utca 174., H-8257 mellékdevecser", "nagy.s..elemer@iskola.hu", 1, "Nagy S. Elemér", 5, "16/1789796" },
					{ 62, "Tatabányai utca 231., H-5576 hetvenfa", "bakos.erzsebet@iskola.hu", 2, "Bakos Erzsébet", 5, "24/0491932" },
					{ 63, "Tótváradi utca 26., H-8127 hátberény", "t..sarközi.tünde@iskola.hu", 1, "T. Sárközi Tünde", 5, "(98)/3981300" },
					{ 64, "Hetvendevecseri utca 179., H-2766 Zalaegerszeg", "dr..j..soós.klara@iskola.hu", 1, "Dr. J. Soós Klára", 5, "(00)/2619211" },
					{ 65, "Soproni utca 80., H-3186 hetvennádasd", "major.petra@iskola.hu", 1, "Major Petra", 5, "0619/0458613" },
					{ 66, "József attila utca 26., H-4372 tapolcanádasd", "dr..e..tóth.julianna@iskola.hu", 1, "Dr. E. Tóth Julianna", 5, "(06)60/3259254" },
					{ 67, "Tótdevecseri utca 188., H-8483 Salgótarján", "farkas.bettina.zsófia@iskola.hu", 1, "Farkas Bettina Zsófia", 5, "0678/9755866" },
					{ 68, "Dózsa györgy utca 198., H-3899 Győr", "a..takacs.maria@iskola.hu", 1, "A. Takács Mária", 5, "(14)/3184313" },
					{ 69, "Hátfai utca 134., H-9218 Ózd", "dr..feher.ferenc.sandor@iskola.hu", 1, "Dr. Fehér Ferenc Sándor", 5, "84/7719542" },
					{ 70, "Kaposvári utca 194., H-6214 ligetháza", "antal.nagy.vivien@iskola.hu", 2, "Antal Nagy Vivien", 5, "(06)57/6060022" },
					{ 71, "Dózsa györgy utca 34., H-2377 hídvára", "dr..orosz.horvath.tibor@iskola.hu", 2, "Dr. Orosz Horváth Tibor", 5, "34/7785305" },
					{ 72, "Egeri utca 158., H-9328 mártonfalva", "dr..szabóne.nemeth.maria@iskola.hu", 1, "Dr. Szabóné Németh Mária", 5, "78/1080256" },
					{ 73, "Békéscsabai tér 132., H-4180 váctamásivár", "dr..molnar.peterne@iskola.hu", 2, "Dr. Molnár Péterné", 5, "0629/9500841" },
					{ 74, "Váckereszti utca 74., H-6099 Ózd", "balogne.prof..dr..szabó.maria@iskola.hu", 2, "Balogné Prof. Dr. Szabó Mária", 5, "060/6162306" },
					{ 75, "Oroszkereszti út 232., H-8227 Szeged", "nagy.horvath.istvan@iskola.hu", 1, "Nagy Horváth István", 5, "43/7155017" },
					{ 76, "Békéscsabai utca 169., H-6642 fürdővár", "nagyne.dr..szabó.margit@iskola.hu", 2, "Nagyné Dr. Szabó Margit", 6, "(31)/0109420" },
					{ 77, "Arany jános utca 18., H-3856 hátvár", "dr..lakatos.j..erzsebet@iskola.hu", 2, "Dr. Lakatos J. Erzsébet", 6, "0678/0574508" },
					{ 78, "József attila utca 223., H-6000 mindszentapáti", "oroszne.feher.barbara.anikó@iskola.hu", 1, "Oroszné Fehér Barbara Anikó", 6, "+36863464251" },
					{ 79, "Béke utca 184., H-6101 nagyhátkövesd", "boros.laszlóne@iskola.hu", 1, "Boros Lászlóné", 6, "+36085871946" },
					{ 80, "Kossuth utca 143., H-1333 kunligetkövesd", "tóth.szabolcs.kornel@iskola.hu", 1, "Tóth Szabolcs Kornél", 6, "80/0733333" },
					{ 81, "József attila tér 26., H-6161 kőrös", "t..simon.hanna@iskola.hu", 2, "T. Simon Hanna", 6, "+36228051015" },
					{ 82, "Tiszahídi utca 134., H-2479 tótnémeti", "farkas.m..maria@iskola.hu", 2, "Farkas M. Mária", 6, "061/7534506" },
					{ 83, "Ceglédi utca 124., H-4136 ráchátfa", "farkas.pal.györgy@iskola.hu", 2, "Farkas Pál György", 6, "68/0085204" },
					{ 84, "Somogyháti út 149., H-6395 nagytótbánya", "dr..hajdu.j..barnabas@iskola.hu", 1, "Dr. Hajdu J. Barnabás", 6, "(07)/6861224" },
					{ 85, "Egyházasi utca 234., H-8903 mátrafürdőfa", "tóth.mihalyne.balog.lilla@iskola.hu", 2, "Tóth Mihályné Balog Lilla", 6, "52/0021636" },
					{ 86, "Vári utca 201., H-3200 tótfalva", "dr..nemethne.molnar.bernadett.iren@iskola.hu", 1, "Dr. Némethné Molnár Bernadett Irén", 6, "+36507366852" },
					{ 87, "Szigetszentmiklósi utca 98., H-7485 Sopron", "d..katona.istvan@iskola.hu", 1, "D. Katona István", 6, "66/7418331" },
					{ 88, "Fürdővárosi utca 15., H-2294 Érd", "nagyne.pinter.barbara@iskola.hu", 2, "Nagyné Pintér Barbara", 6, "(06)42/0746965" },
					{ 89, "Tapolcahalasi tér 121., H-5544 Ózd", "horvath.brigitta.eva@iskola.hu", 2, "Horváth Brigitta Éva", 6, "+36797140123" },
					{ 90, "Petőfi utca 238., H-5775 Kecskemét", "dr..sipos.ferencne@iskola.hu", 2, "Dr. Sipos Ferencné", 6, "+36392380289" },
					{ 91, "Érdi utca 169., H-2126 mindszentvár", "horvath.gaborne.kovacs.anna@iskola.hu", 2, "Horváth Gáborné Kovács Anna", 7, "+36610934885" },
					{ 92, "Mindszentharasztii utca 46., H-7428 Győr", "kovacsne.szabó.piroska.anna@iskola.hu", 2, "Kovácsné Szabó Piroska Anna", 7, "(51)/1178363" },
					{ 93, "Szabadság utca 100., H-7451 rácmindszentvára", "szabó.melinda.beata@iskola.hu", 2, "Szabó Melinda Beáta", 7, "30/2169346" },
					{ 94, "Szabadság utca 37., H-3181 mindszentvár", "dr..farkas.david@iskola.hu", 1, "Dr. Farkas Dávid", 7, "+36353461431" },
					{ 95, "Nagymindszenti utca 119., H-7640 váchátkövesd", "szilagyi.gabor.janos@iskola.hu", 2, "Szilágyi Gábor János", 7, "(06)72/4458362" },
					{ 96, "Ady endre utca 159., H-2762 devecser", "horvath.csaba.istvan@iskola.hu", 2, "Horváth Csaba István", 7, "061/3462142" },
					{ 97, "Újtamásii utca 202., H-3556 Veszprém", "nagy.janosne@iskola.hu", 2, "Nagy Jánosné", 7, "063/7692002" },
					{ 98, "Petőfi sándor utca 78., H-6626 Mosonmagyaróvár", "tóth.boglarka@iskola.hu", 1, "Tóth Boglárka", 7, "74/1125040" },
					{ 99, "Kaposvári utca 66., H-7117 alsótamásiapáti", "dr..török.sandorne@iskola.hu", 1, "Dr. Török Sándorné", 7, "05/4520987" },
					{ 100, "Fürdőváradi utca 59., H-8790 borsodtamásifalva", "dr..boros.hegedűs.judit@iskola.hu", 2, "Dr. Boros Hegedűs Judit", 7, "08/1109579" },
					{ 101, "Mellékkőrösi utca 13., H-5986 pusztatótapáti", "prof..dr..nagy.v..janos@iskola.hu", 1, "Prof. Dr. Nagy V. János", 7, "(06)95/3797842" },
					{ 102, "Kuni utca 108., H-5187 keresztfalu", "veres.józsef.barnabas@iskola.hu", 2, "Veres József Barnabás", 7, "55/9346857" },
					{ 103, "Arany jános utca 65., H-9109 tapolcaváros", "szűcs.danielne@iskola.hu", 1, "Szűcs Dánielné", 7, "(96)/7841031" },
					{ 104, "Dózsa györgy utca 179., H-6360 Győr", "szalai.f..balazs@iskola.hu", 2, "Szalai F. Balázs", 7, "0612/6719888" },
					{ 105, "Tatabányai utca 171., H-4562 mezőtapolcahida", "meszarosne.balla.maria@iskola.hu", 2, "Mészárosné Balla Mária", 7, "062/0221843" },
					{ 106, "Dunaújvárosi utca 77., H-6993 keresztkőrös", "nagy.balla.szilvia@iskola.hu", 1, "Nagy Balla Szilvia", 8, "70/6958218" },
					{ 107, "József attila utca 169., H-9412 bácshídvég", "e..marton.andrea@iskola.hu", 2, "É. Márton Andrea", 8, "(87)/7997961" },
					{ 108, "Fürdőhalasi utca 38., H-2353 rácmindszentapáti", "dr..fodor.hajnalka.anikó@iskola.hu", 2, "Dr. Fodor Hajnalka Anikó", 8, "88/2901643" },
					{ 109, "Kövesdi utca 244., H-9001 kismindszentharaszti", "gaspar.ildikó.zsuzsanna@iskola.hu", 2, "Gáspár Ildikó Zsuzsanna", 8, "43/2544888" },
					{ 110, "Ady endre utca 88., H-1644 szerbkeresztfa", "dr..horvath.kovacs.piroska@iskola.hu", 1, "Dr. Horváth Kovács Piroska", 8, "+36962974611" },
					{ 111, "Nyéktamásii út 191., H-6865 Zalaegerszeg", "dr..nemeth.szilvia.erzsebet@iskola.hu", 2, "Dr. Németh Szilvia Erzsébet", 8, "065/6481526" },
					{ 112, "Hátnádasdi utca 112., H-3114 kismellékapáti", "papp.bodnar.andras@iskola.hu", 2, "Papp Bodnár András", 8, "(06)20/8951521" },
					{ 113, "Petőfi utca 32., H-3529 hida", "m..szűcs.julianna@iskola.hu", 2, "M. Szűcs Julianna", 8, "43/8072350" },
					{ 114, "Arany jános tér 107., H-3389 belsőmártonhida", "farkas.orsolya@iskola.hu", 1, "Farkas Orsolya", 8, "0697/0844391" },
					{ 115, "Miskolci utca 232., H-9071 hátvár", "dr..nagy.viktória@iskola.hu", 2, "Dr. Nagy Viktória", 8, "30/6500444" },
					{ 116, "Tótvári utca 165., H-8628 Szombathely", "dr..kozma.e..terezia@iskola.hu", 2, "Dr. Kozma E. Terézia", 8, "(83)/2000415" },
					{ 117, "Békési utca 160., H-8723 hetvenvár", "balogne.dr..bognar.erzsebet@iskola.hu", 1, "Balogné Dr. Bognár Erzsébet", 8, "064/8817110" },
					{ 118, "Mezőmártoni utca 50., H-9623 Békéscsaba", "magyar.gaborne.tóth.erzsebet@iskola.hu", 2, "Magyar Gáborné Tóth Erzsébet", 8, "0615/5534672" },
					{ 119, "Dunaújvárosi utca 107., H-9100 Veszprém", "dr..szücs.margit.noemi@iskola.hu", 1, "Dr. Szücs Margit Noémi", 8, "067/5247200" },
					{ 120, "Szegedi utca 237., H-3330 mindszentvég", "dr..balogh.janosne@iskola.hu", 1, "Dr. Balogh Jánosné", 8, "064/5337423" }
		});
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: new object[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 66, 67, 68, 69, 70, 71, 72, 73, 74, 75, 76, 77, 78, 79, 80, 81, 82, 83, 84, 85, 86, 87, 88, 89, 90, 91, 92, 93, 94, 95, 96, 97, 98, 99, 100, 101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 112, 113, 114, 115, 116, 117, 118, 119, 120 });

            

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "Students",
                newName: "Adress");
        }
    }
}
