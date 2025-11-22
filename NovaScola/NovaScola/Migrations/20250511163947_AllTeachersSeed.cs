using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NovaScola.Migrations
{
    /// <inheritdoc />
    public partial class AllTeachersSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Teachers",
                columns: new[] { "id", "Adress", "Email", "Name", "Subject", "phoneNumber" },
                values: new object[,]
                {
                    { 1, "Budapest, Kossuth út 1.", "nagy.bela@iskola.hu", "Nagy Béla", "Matematika", "+36201234567" },
                    { 2, "Debrecen, Piac utca 2.", "kiss.erika@iskola.hu", "Kiss Erika", "Magyar nyelv", "+36301234568" },
                    { 3, "Szeged, Fő tér 3.", "szabo.gabor@iskola.hu", "Szabó Gábor", "Történelem", "+36201234569" },
                    { 4, "Pécs, Jakabhegyi út 4.", "horvath.mariann@iskola.hu", "Horváth Mariann", "Fizika", "+36301234570" },
                    { 5, "Győr, Baross út 5.", "varga.istvan@iskola.hu", "Varga István", "Kémia", "+36201234571" },
                    { 6, "Miskolc, Széchenyi utca 6.", "molnar.judit@iskola.hu", "Molnár Judit", "Biológia", "+36301234572" },
                    { 7, "Nyíregyháza, Kossuth tér 7.", "farkas.peter@iskola.hu", "Farkas Péter", "Angol nyelv", "+36201234573" },
                    { 8, "Kecskemét, Katona tér 8.", "kovacs.anna@iskola.hu", "Kovács Anna", "Német nyelv", "+36301234574" },
                    { 9, "Szombathely, Károlyi utca 9.", "takacs.zoltan@iskola.hu", "Takács Zoltán", "Informatika", "+36201234575" },
                    { 10, "Szolnok, Tiszai út 10.", "juhasz.eszter@iskola.hu", "Juhász Eszter", "Testnevelés", "+36301234576" },
                    { 11, "Eger, Dobó tér 11.", "balogh.miklos@iskola.hu", "Balogh Miklós", "Földrajz", "+36201234577" },
                    { 12, "Tatabánya, Fő utca 12.", "papp.ilona@iskola.hu", "Papp Ilona", "Művészettörténet", "+36301234578" },
                    { 13, "Kaposvár, Berzsenyi utca 13.", "lakatos.ferenc@iskola.hu", "Lakatos Ferenc", "Filozófia", "+36201234579" },
                    { 14, "Veszprém, Óváros tér 14.", "gal.gabriella@iskola.hu", "Gál Gabriella", "Zene", "+36301234580" },
                    { 15, "Békéscsaba, Andrássy út 15.", "racz.andras@iskola.hu", "Rácz András", "Rajz", "+36201234581" },
                    { 16, "Salgótarján, Rákóczi út 16.", "biro.katalin@iskola.hu", "Bíró Katalin", "Technika", "+36301234582" },
                    { 17, "Dunaújváros, Vasmű út 17.", "szucs.laszlo@iskola.hu", "Szűcs László", "Dráma", "+36201234583" },
                    { 18, "Szekszárd, Béla tér 18.", "toth.monika@iskola.hu", "Tóth Mónika", "Pszichológia", "+36301234584" },
                    { 19, "Érd, Kossuth utca 19.", "feher.tamas@iskola.hu", "Fehér Tamás", "Szociológia", "+36201234585" },
                    { 20, "Sopron, Fő tér 20.", "voros.zsuzsanna@iskola.hu", "Vörös Zsuzsanna", "Gazdaságtan", "+36301234586" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "id",
                keyValue: 20);
        }
    }
}
