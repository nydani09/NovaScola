using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NovaScola.Migrations
{
    /// <inheritdoc />
    public partial class SeedAllStudents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "id", "Address", "Email", "Gender", "Name", "attendClass", "phoneNumber" },
                values: new object[,]
                {
                    { 21, "Budapest, Kossuth út 1.", "nagy.anna1@iskola.hu", 2, "Nagy Anna", 1, "+36201234561" },
                    { 22, "Debrecen, Piac utca 2.", "kiss.bela1@iskola.hu", 1, "Kiss Béla", 1, "+36301234562" },
                    { 23, "Szeged, Fő tér 3.", "szabo.cecilia1@iskola.hu", 2, "Szabó Cecília", 1, "+36201234563" },
                    { 24, "Pécs, Jakabhegyi út 4.", "horvath.daniel1@iskola.hu", 1, "Horváth Dániel", 1, "+36301234564" },
                    { 25, "Győr, Baross út 5.", "varga.eszter1@iskola.hu", 2, "Varga Eszter", 1, "+36201234565" },
                    { 26, "Miskolc, Széchenyi utca 6.", "molnar.ferenc1@iskola.hu", 1, "Molnár Ferenc", 1, "+36301234566" },
                    { 27, "Nyíregyháza, Kossuth tér 7.", "farkas.gabor1@iskola.hu", 1, "Farkas Gábor", 1, "+36201234567" },
                    { 28, "Kecskemét, Katona tér 8.", "kovacs.henrietta1@iskola.hu", 2, "Kovács Henrietta", 1, "+36301234568" },
                    { 29, "Szombathely, Károlyi utca 9.", "takacs.istvan1@iskola.hu", 1, "Takács István", 1, "+36201234569" },
                    { 30, "Szolnok, Tiszai út 10.", "juhasz.judit1@iskola.hu", 2, "Juhász Judit", 1, "+36301234570" },
                    { 31, "Eger, Dobó tér 11.", "nemeth.krisztian2@iskola.hu", 1, "Németh Krisztián", 2, "+36202234561" },
                    { 32, "Tatabánya, Fő utca 12.", "balogh.lilla2@iskola.hu", 2, "Balogh Lilla", 2, "+36302234562" },
                    { 33, "Kaposvár, Berzsenyi utca 13.", "papp.miklos2@iskola.hu", 1, "Papp Miklós", 2, "+36202234563" },
                    { 34, "Veszprém, Óváros tér 14.", "lakatos.nikolett2@iskola.hu", 2, "Lakatos Nikolett", 2, "+36302234564" },
                    { 35, "Békéscsaba, Andrássy út 15.", "gal.orsolya2@iskola.hu", 2, "Gál Orsolya", 2, "+36202234565" },
                    { 36, "Salgótarján, Rákóczi út 16.", "racz.peter2@iskola.hu", 1, "Rácz Péter", 2, "+36302234566" },
                    { 37, "Dunaújváros, Vasmű út 17.", "biro.reka2@iskola.hu", 2, "Bíró Réka", 2, "+36202234567" },
                    { 38, "Szekszárd, Béla tér 18.", "szucs.sandor2@iskola.hu", 1, "Szűcs Sándor", 2, "+36302234568" },
                    { 39, "Érd, Kossuth utca 19.", "toth.tamas2@iskola.hu", 1, "Tóth Tamás", 2, "+36202234569" },
                    { 40, "Sopron, Fő tér 20.", "feher.ulrika2@iskola.hu", 2, "Fehér Ulrika", 2, "+36302234570" },
                    { 41, "Szentes, Petőfi utca 21.", "voros.viktor3@iskola.hu", 1, "Vörös Viktor", 3, "+36203234561" },
                    { 42, "Hódmezővásárhely, Kossuth tér 22.", "magyar.zsuzsanna3@iskola.hu", 2, "Magyar Zsuzsanna", 3, "+36303234562" },
                    { 43, "Cegléd, Dózsa út 23.", "fodor.adam3@iskola.hu", 1, "Fodor Ádám", 3, "+36203234563" },
                    { 44, "Baja, Széchenyi utca 24.", "kiraly.barbara3@iskola.hu", 2, "Király Barbara", 3, "+36303234564" },
                    { 45, "Orosháza, Kossuth tér 25.", "lukacs.csaba3@iskola.hu", 1, "Lukács Csaba", 3, "+36203234565" },
                    { 46, "Kazincbarcika, Fő út 26.", "meszaros.dalma3@iskola.hu", 2, "Mészáros Dalma", 3, "+36303234566" },
                    { 47, "Gyöngyös, Kossuth utca 27.", "novak.erik3@iskola.hu", 1, "Novák Erik", 3, "+36203234567" },
                    { 48, "Szigetszentmiklós, Ady Endre út 28.", "orsos.fanni3@iskola.hu", 2, "Orsós Fanni", 3, "+36303234568" },
                    { 49, "Pápa, Bajcsy-Zsilinszky út 29.", "pinter.gergo3@iskola.hu", 1, "Pintér Gergő", 3, "+36203234569" },
                    { 50, "Gödöllő, Szent István tér 30.", "simon.hanna3@iskola.hu", 2, "Simon Hanna", 3, "+36303234570" },
                    { 51, "Dunakeszi, Petőfi utca 31.", "torok.istvan4@iskola.hu", 1, "Török István", 4, "+36204234561" },
                    { 52, "Szentendre, Fő tér 32.", "urban.julia4@iskola.hu", 2, "Urbán Júlia", 4, "+36304234562" },
                    { 53, "Vác, Március 15. tér 33.", "varadi.karoly4@iskola.hu", 1, "Váradi Károly", 4, "+36204234563" },
                    { 54, "Göd, Rákóczi út 34.", "zsoldos.lili4@iskola.hu", 2, "Zsoldos Lili", 4, "+36304234564" },
                    { 55, "Törökbálint, Kossuth utca 35.", "bakos.mate4@iskola.hu", 1, "Bakos Máté", 4, "+36204234565" },
                    { 56, "Budakalász, Fő út 36.", "csizmadia.nora4@iskola.hu", 2, "Csizmadia Nóra", 4, "+36304234566" },
                    { 57, "Pilisvörösvár, Szabadság tér 37.", "dudas.oliver4@iskola.hu", 1, "Dudás Olivér", 4, "+36204234567" },
                    { 58, "Solymár, Kossuth Lajos utca 38.", "elias.petra4@iskola.hu", 2, "Éliás Petra", 4, "+36304234568" },
                    { 59, "Üröm, Rákóczi út 39.", "fabian.richard4@iskola.hu", 1, "Fábián Richárd", 4, "+36204234569" },
                    { 60, "Pilisborosjenő, Petőfi Sándor utca 40.", "gereben.szilvia4@iskola.hu", 2, "Gereben Szilvia", 4, "+36304234570" },
                    { 61, "Budapest, Váci út 41.", "hegedus.aron5@iskola.hu", 1, "Hegedűs Áron", 5, "+36205234561" },
                    { 62, "Debrecen, Péterfia utca 42.", "illes.bianka5@iskola.hu", 2, "Illés Bianka", 5, "+36305234562" },
                    { 63, "Szeged, Tisza Lajos körút 43.", "jonas.csongor5@iskola.hu", 1, "Jónás Csongor", 5, "+36205234563" },
                    { 64, "Pécs, Szabadság utca 44.", "kelemen.dora5@iskola.hu", 2, "Kelemen Dóra", 5, "+36305234564" },
                    { 65, "Győr, Baross Gábor út 45.", "lengyel.elemer5@iskola.hu", 1, "Lengyel Elemér", 5, "+36205234565" },
                    { 66, "Miskolc, Szinvapark 46.", "mate.fruzsina5@iskola.hu", 2, "Máté Fruzsina", 5, "+36305234566" },
                    { 67, "Nyíregyháza, Sóstói út 47.", "nemeth.gaspar5@iskola.hu", 1, "Németh Gáspár", 5, "+36205234567" },
                    { 68, "Kecskemét, Katona József tér 48.", "orosz.henrietta5@iskola.hu", 2, "Orosz Henrietta", 5, "+36305234568" },
                    { 69, "Szombathely, Károlyi utca 49.", "pal.istvan5@iskola.hu", 1, "Pál István", 5, "+36205234569" },
                    { 70, "Szolnok, Tiszai út 50.", "quintilla.judit5@iskola.hu", 2, "Quintilla Judit", 5, "+36305234570" },
                    { 71, "Eger, Dobó tér 51.", "rozsa.karoly5@iskola.hu", 1, "Rózsa Károly", 5, "+36205234571" },
                    { 72, "Tatabánya, Fő utca 52.", "sipos.liliana5@iskola.hu", 2, "Sipos Liliána", 5, "+36305234572" },
                    { 73, "Kaposvár, Berzsenyi utca 53.", "torok.marton5@iskola.hu", 1, "Török Márton", 5, "+36205234573" },
                    { 74, "Veszprém, Óváros tér 54.", "ujvari.nikolett5@iskola.hu", 2, "Ujvári Nikolett", 5, "+36305234574" },
                    { 75, "Békéscsaba, Andrássy út 55.", "vincze.orsolya5@iskola.hu", 2, "Vincze Orsolya", 5, "+36205234575" },
                    { 76, "Salgótarján, Rákóczi út 56.", "weber.peter5@iskola.hu", 1, "Wéber Péter", 5, "+36305234576" },
                    { 77, "Dunaújváros, Vasmű út 57.", "xaver.reka5@iskola.hu", 2, "Xavér Réka", 5, "+36205234577" },
                    { 78, "Szekszárd, Béla tér 58.", "yvett.sandor5@iskola.hu", 1, "Yvett Sándor", 5, "+36305234578" },
                    { 79, "Érd, Kossuth utca 59.", "zentai.tamas5@iskola.hu", 1, "Zentai Tamás", 5, "+36205234579" },
                    { 80, "Sopron, Fő tér 60.", "adam.ulrika5@iskola.hu", 2, "Ádám Ulrika", 5, "+36305234580" },
                    { 81, "Szentes, Petőfi utca 61.", "ban.viktor6@iskola.hu", 1, "Bán Viktor", 6, "+36206234561" },
                    { 82, "Hódmezővásárhely, Kossuth tér 62.", "csonka.zsuzsanna6@iskola.hu", 2, "Csonka Zsuzsanna", 6, "+36306234562" },
                    { 83, "Cegléd, Dózsa út 63.", "dombi.adam6@iskola.hu", 1, "Dombi Ádám", 6, "+36206234563" },
                    { 84, "Baja, Széchenyi utca 64.", "esztergalyos.barbara6@iskola.hu", 2, "Esztergályos Barbara", 6, "+36306234564" },
                    { 85, "Orosháza, Kossuth tér 65.", "fulop.csaba6@iskola.hu", 1, "Fülöp Csaba", 6, "+36206234565" },
                    { 86, "Kazincbarcika, Fő út 66.", "gal.dalma6@iskola.hu", 2, "Gál Dalma", 6, "+36306234566" },
                    { 87, "Gyöngyös, Kossuth utca 67.", "hajdu.erik6@iskola.hu", 1, "Hajdu Erik", 6, "+36206234567" },
                    { 88, "Szigetszentmiklós, Ady Endre út 68.", "irinyi.fanni6@iskola.hu", 2, "Irinyi Fanni", 6, "+36306234568" },
                    { 89, "Pápa, Bajcsy-Zsilinszky út 69.", "juhasz.gergo6@iskola.hu", 1, "Juhász Gergő", 6, "+36206234569" },
                    { 90, "Gödöllő, Szent István tér 70.", "kovacs.hanna6@iskola.hu", 2, "Kovács Hanna", 6, "+36306234570" },
                    { 91, "Dunakeszi, Petőfi utca 71.", "laszlo.istvan6@iskola.hu", 1, "László István", 6, "+36206234571" },
                    { 92, "Szentendre, Fő tér 72.", "molnar.julia6@iskola.hu", 2, "Molnár Júlia", 6, "+36306234572" },
                    { 93, "Vác, Március 15. tér 73.", "nagy.karoly6@iskola.hu", 1, "Nagy Károly", 6, "+36206234573" },
                    { 94, "Göd, Rákóczi út 74.", "olah.lili6@iskola.hu", 2, "Olah Lili", 6, "+36306234574" },
                    { 95, "Törökbálint, Kossuth utca 75.", "pinter.mate6@iskola.hu", 1, "Pintér Máté", 6, "+36206234575" },
                    { 96, "Budakalász, Fő út 76.", "quittner.nora6@iskola.hu", 2, "Quittner Nóra", 6, "+36306234576" },
                    { 97, "Pilisvörösvár, Szabadság tér 77.", "richter.oliver6@iskola.hu", 1, "Richter Olivér", 6, "+36206234577" },
                    { 98, "Solymár, Kossuth Lajos utca 78.", "simon.petra6@iskola.hu", 2, "Simon Petra", 6, "+36306234578" },
                    { 99, "Üröm, Rákóczi út 79.", "toth.richard6@iskola.hu", 1, "Tóth Richárd", 6, "+36206234579" },
                    { 100, "Pilisborosjenő, Petőfi Sándor utca 80.", "ujlaki.szilvia6@iskola.hu", 2, "Ujlaki Szilvia", 6, "+36306234580" },
                    { 101, "Budapest, Váci út 81.", "varga.aron7@iskola.hu", 1, "Varga Áron", 7, "+36207234561" },
                    { 102, "Debrecen, Péterfia utca 82.", "weber.bianka7@iskola.hu", 2, "Wéber Bianka", 7, "+36307234562" },
                    { 103, "Szeged, Tisza Lajos körút 83.", "xantus.csongor7@iskola.hu", 1, "Xantus Csongor", 7, "+36207234563" },
                    { 104, "Pécs, Szabadság utca 84.", "yvette.dora7@iskola.hu", 2, "Yvette Dóra", 7, "+36307234564" },
                    { 105, "Győr, Baross Gábor út 85.", "zombori.elemer7@iskola.hu", 1, "Zombori Elemér", 7, "+36207234565" },
                    { 106, "Miskolc, Szinvapark 86.", "abraham.fruzsina7@iskola.hu", 2, "Ábrahám Fruzsina", 7, "+36307234566" },
                    { 107, "Nyíregyháza, Sóstói út 87.", "bodrogi.gaspar7@iskola.hu", 1, "Bodrogi Gáspár", 7, "+36207234567" },
                    { 108, "Kecskemét, Katona József tér 88.", "csapo.henrietta7@iskola.hu", 2, "Csapó Henrietta", 7, "+36307234568" },
                    { 109, "Szombathely, Károlyi utca 89.", "dekany.istvan7@iskola.hu", 1, "Dékány István", 7, "+36207234569" },
                    { 110, "Szolnok, Tiszai út 90.", "erdei.judit7@iskola.hu", 2, "Erdei Judit", 7, "+36307234570" },
                    { 111, "Eger, Dobó tér 91.", "farkas.karoly7@iskola.hu", 1, "Farkas Károly", 7, "+36207234571" },
                    { 112, "Tatabánya, Fő utca 92.", "grosz.liliana7@iskola.hu", 2, "Grosz Liliána", 7, "+36307234572" },
                    { 113, "Kaposvár, Berzsenyi utca 93.", "hegedus.marton7@iskola.hu", 1, "Hegedüs Márton", 7, "+36207234573" },
                    { 114, "Veszprém, Óváros tér 94.", "illes.nikolett7@iskola.hu", 2, "Illés Nikolett", 7, "+36307234574" },
                    { 115, "Békéscsaba, Andrássy út 95.", "jonas.orsolya7@iskola.hu", 2, "Jónás Orsolya", 7, "+36207234575" },
                    { 116, "Salgótarján, Rákóczi út 96.", "kiss.peter7@iskola.hu", 1, "Kiss Péter", 7, "+36307234576" },
                    { 117, "Dunaújváros, Vasmű út 97.", "lakatos.reka7@iskola.hu", 2, "Lakatos Réka", 7, "+36207234577" },
                    { 118, "Szekszárd, Béla tér 98.", "meszaros.sandor7@iskola.hu", 1, "Mészáros Sándor", 7, "+36307234578" },
                    { 119, "Érd, Kossuth utca 99.", "novak.tamas7@iskola.hu", 1, "Novák Tamás", 7, "+36207234579" },
                    { 120, "Sopron, Fő tér 100.", "orosz.ulrika7@iskola.hu", 2, "Orosz Ulrika", 7, "+36307234580" },
                    { 121, "Szentes, Petőfi utca 101.", "papp.viktor8@iskola.hu", 1, "Papp Viktor", 8, "+36208234561" },
                    { 122, "Hódmezővásárhely, Kossuth tér 102.", "quintil.zsuzsanna8@iskola.hu", 2, "Quintil Zsuzsanna", 8, "+36308234562" },
                    { 123, "Cegléd, Dózsa út 103.", "racz.adam8@iskola.hu", 1, "Rácz Ádám", 8, "+36208234563" },
                    { 124, "Baja, Széchenyi utca 104.", "simon.barbara8@iskola.hu", 2, "Simon Barbara", 8, "+36308234564" },
                    { 125, "Orosháza, Kossuth tér 105.", "torok.csaba8@iskola.hu", 1, "Török Csaba", 8, "+36208234565" },
                    { 126, "Kazincbarcika, Fő út 106.", "ujvari.dalma8@iskola.hu", 2, "Ujvári Dalma", 8, "+36308234566" },
                    { 127, "Gyöngyös, Kossuth utca 107.", "vincze.erik8@iskola.hu", 1, "Vincze Erik", 8, "+36208234567" },
                    { 128, "Szigetszentmiklós, Ady Endre út 108.", "weber.fanni8@iskola.hu", 2, "Wéber Fanni", 8, "+36308234568" },
                    { 129, "Pápa, Bajcsy-Zsilinszky út 109.", "xaver.gergo8@iskola.hu", 1, "Xavér Gergő", 8, "+36208234569" },
                    { 130, "Gödöllő, Szent István tér 110.", "yvett.hanna8@iskola.hu", 2, "Yvett Hanna", 8, "+36308234570" },
                    { 131, "Dunakeszi, Petőfi utca 111.", "zsolt.istvan8@iskola.hu", 1, "Zsolt István", 8, "+36208234571" },
                    { 132, "Szentendre, Fő tér 112.", "acs.julia8@iskola.hu", 2, "Ács Júlia", 8, "+36308234572" },
                    { 133, "Vác, Március 15. tér 113.", "ban.karoly8@iskola.hu", 1, "Bán Károly", 8, "+36208234573" },
                    { 134, "Göd, Rákóczi út 114.", "csonka.lili8@iskola.hu", 2, "Csonka Lili", 8, "+36308234574" },
                    { 135, "Törökbálint, Kossuth utca 115.", "dombi.mate8@iskola.hu", 1, "Dombi Máté", 8, "+36208234575" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "id",
                keyValue: 135);
        }
    }
}
