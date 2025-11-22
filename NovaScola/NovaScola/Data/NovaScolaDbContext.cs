using Microsoft.EntityFrameworkCore;
using NovaScola.Entity;
using System.Reflection;

namespace NovaScola.Data
{
	public class NovaScolaDbContext : DbContext
	{
		public DbSet<Student> Students { get; set; }
		public DbSet<Teacher> Teachers { get; set; }
		public DbSet<User> Users { get; set; }
		public NovaScolaDbContext()
		{
			
		}
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			string connString = @"Data Source = (localdb)\MSSQLLocalDB; Initial Catalog = nova_scola; Integrated Security=True; MultipleActiveResultSets=true";
			optionsBuilder.UseSqlServer(connString);
			base.OnConfiguring(optionsBuilder);
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<User>().HasData(
				new User()
				{
					id = 1,
					name = "Nyikos Daniel",
					email = "nyikos.dani09@gmail.com",
					password = "Gether23",
					Identity = identity.admin
				},
				new User()
				{
					id = 2,
					name = "Futty Imre",
					email = "futtyimre69@gmail.com",
					password = "hellobello",
					Identity = identity.student
				},
				new User()
				{
					id=3,
					name="John Doe",
					email="johndoe@gmail.com",
					password="johndoe",
					Identity = identity.teacher
				},
				new User()
				{
					id = 4,
					name = "Szabó Tamás",
					email = "tomika2001@gmail.com",
					password = "tamas1234",
					Identity = identity.parent
				}
			);

			modelBuilder.Entity<Student>().HasData(
			// 1. osztály (5 diák)
		new Student { id = 1, Name = "Kiss Bence", attendClass = 1, Gender = gender.male, Email = "kiss.bence1@iskola.hu", phoneNumber = "+36201234567", Address = "Budapest, Petőfi utca 12." },
		new Student { id = 2, Name = "Nagy Anna", attendClass = 1, Gender = gender.female, Email = "nagy.anna1@iskola.hu", phoneNumber = "+36302345678", Address = "Debrecen, Kossuth tér 5." },
		new Student { id = 3, Name = "Tóth Gábor", attendClass = 1, Gender = gender.male, Email = "toth.gabor1@iskola.hu", phoneNumber = "+36703456789", Address = "Szeged, Arany János utca 7." },
		new Student { id = 4, Name = "Szabó Luca", attendClass = 1, Gender = gender.female, Email = "szabo.luca1@iskola.hu", phoneNumber = "+36304567890", Address = "Pécs, Ady Endre út 3." },
		new Student { id = 5, Name = "Horváth Máté", attendClass = 1, Gender = gender.male, Email = "horvath.mate1@iskola.hu", phoneNumber = "+36205678901", Address = "Győr, Béke tér 8." },

			// 2. osztály (5 diák)
		new Student { id = 6, Name = "Varga Zsófia", attendClass = 2, Gender = gender.female, Email = "varga.zsofia2@iskola.hu", phoneNumber = "+36306789012", Address = "Miskolc, Petőfi utca 15." },
		new Student { id = 7, Name = "Molnár Dávid", attendClass = 2, Gender = gender.male, Email = "molnar.david2@iskola.hu", phoneNumber = "+36207890123", Address = "Nyíregyháza, Kossuth tér 9." },
		new Student { id = 8, Name = "Farkas Emma", attendClass = 2, Gender = gender.female, Email = "farkas.emma2@iskola.hu", phoneNumber = "+36308901234", Address = "Budapest, Arany János utca 22." },
		new Student { id = 9, Name = "Kovács Bálint", attendClass = 2, Gender = gender.male, Email = "kovacs.balint2@iskola.hu", phoneNumber = "+36209012345", Address = "Debrecen, Ady Endre út 17." },
		new Student { id = 10, Name = "Takács Dóra", attendClass = 2, Gender = gender.female, Email = "takacs.dora2@iskola.hu", phoneNumber = "+36300123456", Address = "Szeged, Béke tér 4." },

			// 3. osztály (5 diák)
		new Student { id = 11, Name = "Juhász Péter", attendClass = 3, Gender = gender.male, Email = "juhasz.peter3@iskola.hu", phoneNumber = "+36201234567", Address = "Pécs, Petőfi utca 31." },
		new Student { id = 12, Name = "Mészáros Réka", attendClass = 3, Gender = gender.female, Email = "meszaros.reka3@iskola.hu", phoneNumber = "+36302345678", Address = "Győr, Kossuth tér 12." },
		new Student { id = 13, Name = "Papp Tamás", attendClass = 3, Gender = gender.male, Email = "papp.tamas3@iskola.hu", phoneNumber = "+36703456789", Address = "Miskolc, Arany János utca 5." },
		new Student { id = 14, Name = "Fekete Fanni", attendClass = 3, Gender = gender.female, Email = "fekete.fanni3@iskola.hu", phoneNumber = "+36304567890", Address = "Nyíregyháza, Ady Endre út 8." },
		new Student { id = 15, Name = "Balogh Levente", attendClass = 3, Gender = gender.male, Email = "balogh.levente3@iskola.hu", phoneNumber = "+36205678901", Address = "Budapest, Béke tér 19." },

			// 4. osztály (5 diák)
		new Student { id = 16, Name = "Gál Boglárka", attendClass = 4, Gender = gender.female, Email = "gal.boglarka4@iskola.hu", phoneNumber = "+36306789012", Address = "Debrecen, Petőfi utca 42." },
		new Student { id = 17, Name = "Simon Zoltán", attendClass = 4, Gender = gender.male, Email = "simon.zoltan4@iskola.hu", phoneNumber = "+36207890123", Address = "Szeged, Kossuth tér 7." },
		new Student { id = 18, Name = "Rácz Eszter", attendClass = 4, Gender = gender.female, Email = "racz.eszter4@iskola.hu", phoneNumber = "+36308901234", Address = "Pécs, Arany János utca 14." },
		new Student { id = 19, Name = "Oláh Gergő", attendClass = 4, Gender = gender.male, Email = "olah.gergo4@iskola.hu", phoneNumber = "+36209012345", Address = "Győr, Ady Endre út 21." },
		new Student { id = 20, Name = "Bíró Lilla", attendClass = 4, Gender = gender.female, Email = "biro.lilla4@iskola.hu", phoneNumber = "+36300123456", Address = "Miskolc, Béke tér 3." },


		new Student { id = 21, Name = "Nagy Anna", attendClass = 1, Gender = gender.female, Email = "nagy.anna1@iskola.hu", phoneNumber = "+36201234561", Address = "Budapest, Kossuth út 1." },
		new Student { id = 22, Name = "Kiss Béla", attendClass = 1, Gender = gender.male, Email = "kiss.bela1@iskola.hu", phoneNumber = "+36301234562", Address = "Debrecen, Piac utca 2." },
		new Student { id = 23, Name = "Szabó Cecília", attendClass = 1, Gender = gender.female, Email = "szabo.cecilia1@iskola.hu", phoneNumber = "+36201234563", Address = "Szeged, Fő tér 3." },
		new Student { id = 24, Name = "Horváth Dániel", attendClass = 1, Gender = gender.male, Email = "horvath.daniel1@iskola.hu", phoneNumber = "+36301234564", Address = "Pécs, Jakabhegyi út 4." },
		new Student { id = 25, Name = "Varga Eszter", attendClass = 1, Gender = gender.female, Email = "varga.eszter1@iskola.hu", phoneNumber = "+36201234565", Address = "Győr, Baross út 5." },
		new Student { id = 26, Name = "Molnár Ferenc", attendClass = 1, Gender = gender.male, Email = "molnar.ferenc1@iskola.hu", phoneNumber = "+36301234566", Address = "Miskolc, Széchenyi utca 6." },
		new Student { id = 27, Name = "Farkas Gábor", attendClass = 1, Gender = gender.male, Email = "farkas.gabor1@iskola.hu", phoneNumber = "+36201234567", Address = "Nyíregyháza, Kossuth tér 7." },
		new Student { id = 28, Name = "Kovács Henrietta", attendClass = 1, Gender = gender.female, Email = "kovacs.henrietta1@iskola.hu", phoneNumber = "+36301234568", Address = "Kecskemét, Katona tér 8." },
		new Student { id = 29, Name = "Takács István", attendClass = 1, Gender = gender.male, Email = "takacs.istvan1@iskola.hu", phoneNumber = "+36201234569", Address = "Szombathely, Károlyi utca 9." },
		new Student { id = 30, Name = "Juhász Judit", attendClass = 1, Gender = gender.female, Email = "juhasz.judit1@iskola.hu", phoneNumber = "+36301234570", Address = "Szolnok, Tiszai út 10." },
		new Student { id = 31, Name = "Németh Krisztián", attendClass = 2, Gender = gender.male, Email = "nemeth.krisztian2@iskola.hu", phoneNumber = "+36202234561", Address = "Eger, Dobó tér 11." },
		new Student { id = 32, Name = "Balogh Lilla", attendClass = 2, Gender = gender.female, Email = "balogh.lilla2@iskola.hu", phoneNumber = "+36302234562", Address = "Tatabánya, Fő utca 12." },
		new Student { id = 33, Name = "Papp Miklós", attendClass = 2, Gender = gender.male, Email = "papp.miklos2@iskola.hu", phoneNumber = "+36202234563", Address = "Kaposvár, Berzsenyi utca 13." },
		new Student { id = 34, Name = "Lakatos Nikolett", attendClass = 2, Gender = gender.female, Email = "lakatos.nikolett2@iskola.hu", phoneNumber = "+36302234564", Address = "Veszprém, Óváros tér 14." },
		new Student { id = 35, Name = "Gál Orsolya", attendClass = 2, Gender = gender.female, Email = "gal.orsolya2@iskola.hu", phoneNumber = "+36202234565", Address = "Békéscsaba, Andrássy út 15." },
		new Student { id = 36, Name = "Rácz Péter", attendClass = 2, Gender = gender.male, Email = "racz.peter2@iskola.hu", phoneNumber = "+36302234566", Address = "Salgótarján, Rákóczi út 16." },
		new Student { id = 37, Name = "Bíró Réka", attendClass = 2, Gender = gender.female, Email = "biro.reka2@iskola.hu", phoneNumber = "+36202234567", Address = "Dunaújváros, Vasmű út 17." },
		new Student { id = 38, Name = "Szűcs Sándor", attendClass = 2, Gender = gender.male, Email = "szucs.sandor2@iskola.hu", phoneNumber = "+36302234568", Address = "Szekszárd, Béla tér 18." },
		new Student { id = 39, Name = "Tóth Tamás", attendClass = 2, Gender = gender.male, Email = "toth.tamas2@iskola.hu", phoneNumber = "+36202234569", Address = "Érd, Kossuth utca 19." },
		new Student { id = 40, Name = "Fehér Ulrika", attendClass = 2, Gender = gender.female, Email = "feher.ulrika2@iskola.hu", phoneNumber = "+36302234570", Address = "Sopron, Fő tér 20." },
		new Student { id = 41, Name = "Vörös Viktor", attendClass = 3, Gender = gender.male, Email = "voros.viktor3@iskola.hu", phoneNumber = "+36203234561", Address = "Szentes, Petőfi utca 21." },
		new Student { id = 42, Name = "Magyar Zsuzsanna", attendClass = 3, Gender = gender.female, Email = "magyar.zsuzsanna3@iskola.hu", phoneNumber = "+36303234562", Address = "Hódmezővásárhely, Kossuth tér 22." },
		new Student { id = 43, Name = "Fodor Ádám", attendClass = 3, Gender = gender.male, Email = "fodor.adam3@iskola.hu", phoneNumber = "+36203234563", Address = "Cegléd, Dózsa út 23." },
		new Student { id = 44, Name = "Király Barbara", attendClass = 3, Gender = gender.female, Email = "kiraly.barbara3@iskola.hu", phoneNumber = "+36303234564", Address = "Baja, Széchenyi utca 24." },
		new Student { id = 45, Name = "Lukács Csaba", attendClass = 3, Gender = gender.male, Email = "lukacs.csaba3@iskola.hu", phoneNumber = "+36203234565", Address = "Orosháza, Kossuth tér 25." },
		new Student { id = 46, Name = "Mészáros Dalma", attendClass = 3, Gender = gender.female, Email = "meszaros.dalma3@iskola.hu", phoneNumber = "+36303234566", Address = "Kazincbarcika, Fő út 26." },
		new Student { id = 47, Name = "Novák Erik", attendClass = 3, Gender = gender.male, Email = "novak.erik3@iskola.hu", phoneNumber = "+36203234567", Address = "Gyöngyös, Kossuth utca 27." },
		new Student { id = 48, Name = "Orsós Fanni", attendClass = 3, Gender = gender.female, Email = "orsos.fanni3@iskola.hu", phoneNumber = "+36303234568", Address = "Szigetszentmiklós, Ady Endre út 28." },
		new Student { id = 49, Name = "Pintér Gergő", attendClass = 3, Gender = gender.male, Email = "pinter.gergo3@iskola.hu", phoneNumber = "+36203234569", Address = "Pápa, Bajcsy-Zsilinszky út 29." },
		new Student { id = 50, Name = "Simon Hanna", attendClass = 3, Gender = gender.female, Email = "simon.hanna3@iskola.hu", phoneNumber = "+36303234570", Address = "Gödöllő, Szent István tér 30." },
		new Student { id = 51, Name = "Török István", attendClass = 4, Gender = gender.male, Email = "torok.istvan4@iskola.hu", phoneNumber = "+36204234561", Address = "Dunakeszi, Petőfi utca 31." },
		new Student { id = 52, Name = "Urbán Júlia", attendClass = 4, Gender = gender.female, Email = "urban.julia4@iskola.hu", phoneNumber = "+36304234562", Address = "Szentendre, Fő tér 32." },
		new Student { id = 53, Name = "Váradi Károly", attendClass = 4, Gender = gender.male, Email = "varadi.karoly4@iskola.hu", phoneNumber = "+36204234563", Address = "Vác, Március 15. tér 33." },
		new Student { id = 54, Name = "Zsoldos Lili", attendClass = 4, Gender = gender.female, Email = "zsoldos.lili4@iskola.hu", phoneNumber = "+36304234564", Address = "Göd, Rákóczi út 34." },
		new Student { id = 55, Name = "Bakos Máté", attendClass = 4, Gender = gender.male, Email = "bakos.mate4@iskola.hu", phoneNumber = "+36204234565", Address = "Törökbálint, Kossuth utca 35." },
		new Student { id = 56, Name = "Csizmadia Nóra", attendClass = 4, Gender = gender.female, Email = "csizmadia.nora4@iskola.hu", phoneNumber = "+36304234566", Address = "Budakalász, Fő út 36." },
		new Student { id = 57, Name = "Dudás Olivér", attendClass = 4, Gender = gender.male, Email = "dudas.oliver4@iskola.hu", phoneNumber = "+36204234567", Address = "Pilisvörösvár, Szabadság tér 37." },
		new Student { id = 58, Name = "Éliás Petra", attendClass = 4, Gender = gender.female, Email = "elias.petra4@iskola.hu", phoneNumber = "+36304234568", Address = "Solymár, Kossuth Lajos utca 38." },
		new Student { id = 59, Name = "Fábián Richárd", attendClass = 4, Gender = gender.male, Email = "fabian.richard4@iskola.hu", phoneNumber = "+36204234569", Address = "Üröm, Rákóczi út 39." },
		new Student { id = 60, Name = "Gereben Szilvia", attendClass = 4, Gender = gender.female, Email = "gereben.szilvia4@iskola.hu", phoneNumber = "+36304234570", Address = "Pilisborosjenő, Petőfi Sándor utca 40." },
		new Student { id = 61, Name = "Hegedűs Áron", attendClass = 5, Gender = gender.male, Email = "hegedus.aron5@iskola.hu", phoneNumber = "+36205234561", Address = "Budapest, Váci út 41." },
		new Student { id = 62, Name = "Illés Bianka", attendClass = 5, Gender = gender.female, Email = "illes.bianka5@iskola.hu", phoneNumber = "+36305234562", Address = "Debrecen, Péterfia utca 42." },
		new Student { id = 63, Name = "Jónás Csongor", attendClass = 5, Gender = gender.male, Email = "jonas.csongor5@iskola.hu", phoneNumber = "+36205234563", Address = "Szeged, Tisza Lajos körút 43." },
		new Student { id = 64, Name = "Kelemen Dóra", attendClass = 5, Gender = gender.female, Email = "kelemen.dora5@iskola.hu", phoneNumber = "+36305234564", Address = "Pécs, Szabadság utca 44." },
		new Student { id = 65, Name = "Lengyel Elemér", attendClass = 5, Gender = gender.male, Email = "lengyel.elemer5@iskola.hu", phoneNumber = "+36205234565", Address = "Győr, Baross Gábor út 45." },
		new Student { id = 66, Name = "Máté Fruzsina", attendClass = 5, Gender = gender.female, Email = "mate.fruzsina5@iskola.hu", phoneNumber = "+36305234566", Address = "Miskolc, Szinvapark 46." },
		new Student { id = 67, Name = "Németh Gáspár", attendClass = 5, Gender = gender.male, Email = "nemeth.gaspar5@iskola.hu", phoneNumber = "+36205234567", Address = "Nyíregyháza, Sóstói út 47." },
		new Student { id = 68, Name = "Orosz Henrietta", attendClass = 5, Gender = gender.female, Email = "orosz.henrietta5@iskola.hu", phoneNumber = "+36305234568", Address = "Kecskemét, Katona József tér 48." },
		new Student { id = 69, Name = "Pál István", attendClass = 5, Gender = gender.male, Email = "pal.istvan5@iskola.hu", phoneNumber = "+36205234569", Address = "Szombathely, Károlyi utca 49." },
		new Student { id = 70, Name = "Quintilla Judit", attendClass = 5, Gender = gender.female, Email = "quintilla.judit5@iskola.hu", phoneNumber = "+36305234570", Address = "Szolnok, Tiszai út 50." },
		new Student { id = 71, Name = "Rózsa Károly", attendClass = 5, Gender = gender.male, Email = "rozsa.karoly5@iskola.hu", phoneNumber = "+36205234571", Address = "Eger, Dobó tér 51." },
		new Student { id = 72, Name = "Sipos Liliána", attendClass = 5, Gender = gender.female, Email = "sipos.liliana5@iskola.hu", phoneNumber = "+36305234572", Address = "Tatabánya, Fő utca 52." },
		new Student { id = 73, Name = "Török Márton", attendClass = 5, Gender = gender.male, Email = "torok.marton5@iskola.hu", phoneNumber = "+36205234573", Address = "Kaposvár, Berzsenyi utca 53." },
		new Student { id = 74, Name = "Ujvári Nikolett", attendClass = 5, Gender = gender.female, Email = "ujvari.nikolett5@iskola.hu", phoneNumber = "+36305234574", Address = "Veszprém, Óváros tér 54." },
		new Student { id = 75, Name = "Vincze Orsolya", attendClass = 5, Gender = gender.female, Email = "vincze.orsolya5@iskola.hu", phoneNumber = "+36205234575", Address = "Békéscsaba, Andrássy út 55." },
		new Student { id = 76, Name = "Wéber Péter", attendClass = 5, Gender = gender.male, Email = "weber.peter5@iskola.hu", phoneNumber = "+36305234576", Address = "Salgótarján, Rákóczi út 56." },
		new Student { id = 77, Name = "Xavér Réka", attendClass = 5, Gender = gender.female, Email = "xaver.reka5@iskola.hu", phoneNumber = "+36205234577", Address = "Dunaújváros, Vasmű út 57." },
		new Student { id = 78, Name = "Yvett Sándor", attendClass = 5, Gender = gender.male, Email = "yvett.sandor5@iskola.hu", phoneNumber = "+36305234578", Address = "Szekszárd, Béla tér 58." },
		new Student { id = 79, Name = "Zentai Tamás", attendClass = 5, Gender = gender.male, Email = "zentai.tamas5@iskola.hu", phoneNumber = "+36205234579", Address = "Érd, Kossuth utca 59." },
		new Student { id = 80, Name = "Ádám Ulrika", attendClass = 5, Gender = gender.female, Email = "adam.ulrika5@iskola.hu", phoneNumber = "+36305234580", Address = "Sopron, Fő tér 60." },
		new Student { id = 81, Name = "Bán Viktor", attendClass = 6, Gender = gender.male, Email = "ban.viktor6@iskola.hu", phoneNumber = "+36206234561", Address = "Szentes, Petőfi utca 61." },
		new Student { id = 82, Name = "Csonka Zsuzsanna", attendClass = 6, Gender = gender.female, Email = "csonka.zsuzsanna6@iskola.hu", phoneNumber = "+36306234562", Address = "Hódmezővásárhely, Kossuth tér 62." },
		new Student { id = 83, Name = "Dombi Ádám", attendClass = 6, Gender = gender.male, Email = "dombi.adam6@iskola.hu", phoneNumber = "+36206234563", Address = "Cegléd, Dózsa út 63." },
		new Student { id = 84, Name = "Esztergályos Barbara", attendClass = 6, Gender = gender.female, Email = "esztergalyos.barbara6@iskola.hu", phoneNumber = "+36306234564", Address = "Baja, Széchenyi utca 64." },
		new Student { id = 85, Name = "Fülöp Csaba", attendClass = 6, Gender = gender.male, Email = "fulop.csaba6@iskola.hu", phoneNumber = "+36206234565", Address = "Orosháza, Kossuth tér 65." },
		new Student { id = 86, Name = "Gál Dalma", attendClass = 6, Gender = gender.female, Email = "gal.dalma6@iskola.hu", phoneNumber = "+36306234566", Address = "Kazincbarcika, Fő út 66." },
		new Student { id = 87, Name = "Hajdu Erik", attendClass = 6, Gender = gender.male, Email = "hajdu.erik6@iskola.hu", phoneNumber = "+36206234567", Address = "Gyöngyös, Kossuth utca 67." },
		new Student { id = 88, Name = "Irinyi Fanni", attendClass = 6, Gender = gender.female, Email = "irinyi.fanni6@iskola.hu", phoneNumber = "+36306234568", Address = "Szigetszentmiklós, Ady Endre út 68." },
		new Student { id = 89, Name = "Juhász Gergő", attendClass = 6, Gender = gender.male, Email = "juhasz.gergo6@iskola.hu", phoneNumber = "+36206234569", Address = "Pápa, Bajcsy-Zsilinszky út 69." },
		new Student { id = 90, Name = "Kovács Hanna", attendClass = 6, Gender = gender.female, Email = "kovacs.hanna6@iskola.hu", phoneNumber = "+36306234570", Address = "Gödöllő, Szent István tér 70." },
		new Student { id = 91, Name = "László István", attendClass = 6, Gender = gender.male, Email = "laszlo.istvan6@iskola.hu", phoneNumber = "+36206234571", Address = "Dunakeszi, Petőfi utca 71." },
		new Student { id = 92, Name = "Molnár Júlia", attendClass = 6, Gender = gender.female, Email = "molnar.julia6@iskola.hu", phoneNumber = "+36306234572", Address = "Szentendre, Fő tér 72." },
		new Student { id = 93, Name = "Nagy Károly", attendClass = 6, Gender = gender.male, Email = "nagy.karoly6@iskola.hu", phoneNumber = "+36206234573", Address = "Vác, Március 15. tér 73." },
		new Student { id = 94, Name = "Olah Lili", attendClass = 6, Gender = gender.female, Email = "olah.lili6@iskola.hu", phoneNumber = "+36306234574", Address = "Göd, Rákóczi út 74." },
		new Student { id = 95, Name = "Pintér Máté", attendClass = 6, Gender = gender.male, Email = "pinter.mate6@iskola.hu", phoneNumber = "+36206234575", Address = "Törökbálint, Kossuth utca 75." },
		new Student { id = 96, Name = "Quittner Nóra", attendClass = 6, Gender = gender.female, Email = "quittner.nora6@iskola.hu", phoneNumber = "+36306234576", Address = "Budakalász, Fő út 76." },
		new Student { id = 97, Name = "Richter Olivér", attendClass = 6, Gender = gender.male, Email = "richter.oliver6@iskola.hu", phoneNumber = "+36206234577", Address = "Pilisvörösvár, Szabadság tér 77." },
		new Student { id = 98, Name = "Simon Petra", attendClass = 6, Gender = gender.female, Email = "simon.petra6@iskola.hu", phoneNumber = "+36306234578", Address = "Solymár, Kossuth Lajos utca 78." },
		new Student { id = 99, Name = "Tóth Richárd", attendClass = 6, Gender = gender.male, Email = "toth.richard6@iskola.hu", phoneNumber = "+36206234579", Address = "Üröm, Rákóczi út 79." },
		new Student { id = 100, Name = "Ujlaki Szilvia", attendClass = 6, Gender = gender.female, Email = "ujlaki.szilvia6@iskola.hu", phoneNumber = "+36306234580", Address = "Pilisborosjenő, Petőfi Sándor utca 80." },
		new Student { id = 101, Name = "Varga Áron", attendClass = 7, Gender = gender.male, Email = "varga.aron7@iskola.hu", phoneNumber = "+36207234561", Address = "Budapest, Váci út 81." },
		new Student { id = 102, Name = "Wéber Bianka", attendClass = 7, Gender = gender.female, Email = "weber.bianka7@iskola.hu", phoneNumber = "+36307234562", Address = "Debrecen, Péterfia utca 82." },
		new Student { id = 103, Name = "Xantus Csongor", attendClass = 7, Gender = gender.male, Email = "xantus.csongor7@iskola.hu", phoneNumber = "+36207234563", Address = "Szeged, Tisza Lajos körút 83." },
		new Student { id = 104, Name = "Yvette Dóra", attendClass = 7, Gender = gender.female, Email = "yvette.dora7@iskola.hu", phoneNumber = "+36307234564", Address = "Pécs, Szabadság utca 84." },
		new Student { id = 105, Name = "Zombori Elemér", attendClass = 7, Gender = gender.male, Email = "zombori.elemer7@iskola.hu", phoneNumber = "+36207234565", Address = "Győr, Baross Gábor út 85." },
		new Student { id = 106, Name = "Ábrahám Fruzsina", attendClass = 7, Gender = gender.female, Email = "abraham.fruzsina7@iskola.hu", phoneNumber = "+36307234566", Address = "Miskolc, Szinvapark 86." },
		new Student { id = 107, Name = "Bodrogi Gáspár", attendClass = 7, Gender = gender.male, Email = "bodrogi.gaspar7@iskola.hu", phoneNumber = "+36207234567", Address = "Nyíregyháza, Sóstói út 87." },
		new Student { id = 108, Name = "Csapó Henrietta", attendClass = 7, Gender = gender.female, Email = "csapo.henrietta7@iskola.hu", phoneNumber = "+36307234568", Address = "Kecskemét, Katona József tér 88." },
		new Student { id = 109, Name = "Dékány István", attendClass = 7, Gender = gender.male, Email = "dekany.istvan7@iskola.hu", phoneNumber = "+36207234569", Address = "Szombathely, Károlyi utca 89." },
		new Student { id = 110, Name = "Erdei Judit", attendClass = 7, Gender = gender.female, Email = "erdei.judit7@iskola.hu", phoneNumber = "+36307234570", Address = "Szolnok, Tiszai út 90." },
		new Student { id = 111, Name = "Farkas Károly", attendClass = 7, Gender = gender.male, Email = "farkas.karoly7@iskola.hu", phoneNumber = "+36207234571", Address = "Eger, Dobó tér 91." },
		new Student { id = 112, Name = "Grosz Liliána", attendClass = 7, Gender = gender.female, Email = "grosz.liliana7@iskola.hu", phoneNumber = "+36307234572", Address = "Tatabánya, Fő utca 92." },
		new Student { id = 113, Name = "Hegedüs Márton", attendClass = 7, Gender = gender.male, Email = "hegedus.marton7@iskola.hu", phoneNumber = "+36207234573", Address = "Kaposvár, Berzsenyi utca 93." },
		new Student { id = 114, Name = "Illés Nikolett", attendClass = 7, Gender = gender.female, Email = "illes.nikolett7@iskola.hu", phoneNumber = "+36307234574", Address = "Veszprém, Óváros tér 94." },
		new Student { id = 115, Name = "Jónás Orsolya", attendClass = 7, Gender = gender.female, Email = "jonas.orsolya7@iskola.hu", phoneNumber = "+36207234575", Address = "Békéscsaba, Andrássy út 95." },
		new Student { id = 116, Name = "Kiss Péter", attendClass = 7, Gender = gender.male, Email = "kiss.peter7@iskola.hu", phoneNumber = "+36307234576", Address = "Salgótarján, Rákóczi út 96." },
		new Student { id = 117, Name = "Lakatos Réka", attendClass = 7, Gender = gender.female, Email = "lakatos.reka7@iskola.hu", phoneNumber = "+36207234577", Address = "Dunaújváros, Vasmű út 97." },
		new Student { id = 118, Name = "Mészáros Sándor", attendClass = 7, Gender = gender.male, Email = "meszaros.sandor7@iskola.hu", phoneNumber = "+36307234578", Address = "Szekszárd, Béla tér 98." },
		new Student { id = 119, Name = "Novák Tamás", attendClass = 7, Gender = gender.male, Email = "novak.tamas7@iskola.hu", phoneNumber = "+36207234579", Address = "Érd, Kossuth utca 99." },
		new Student { id = 120, Name = "Orosz Ulrika", attendClass = 7, Gender = gender.female, Email = "orosz.ulrika7@iskola.hu", phoneNumber = "+36307234580", Address = "Sopron, Fő tér 100." },
		new Student { id = 121, Name = "Papp Viktor", attendClass = 8, Gender = gender.male, Email = "papp.viktor8@iskola.hu", phoneNumber = "+36208234561", Address = "Szentes, Petőfi utca 101." },
		new Student { id = 122, Name = "Quintil Zsuzsanna", attendClass = 8, Gender = gender.female, Email = "quintil.zsuzsanna8@iskola.hu", phoneNumber = "+36308234562", Address = "Hódmezővásárhely, Kossuth tér 102." },
		new Student { id = 123, Name = "Rácz Ádám", attendClass = 8, Gender = gender.male, Email = "racz.adam8@iskola.hu", phoneNumber = "+36208234563", Address = "Cegléd, Dózsa út 103." },
		new Student { id = 124, Name = "Simon Barbara", attendClass = 8, Gender = gender.female, Email = "simon.barbara8@iskola.hu", phoneNumber = "+36308234564", Address = "Baja, Széchenyi utca 104." },
		new Student { id = 125, Name = "Török Csaba", attendClass = 8, Gender = gender.male, Email = "torok.csaba8@iskola.hu", phoneNumber = "+36208234565", Address = "Orosháza, Kossuth tér 105." },
		new Student { id = 126, Name = "Ujvári Dalma", attendClass = 8, Gender = gender.female, Email = "ujvari.dalma8@iskola.hu", phoneNumber = "+36308234566", Address = "Kazincbarcika, Fő út 106." },
		new Student { id = 127, Name = "Vincze Erik", attendClass = 8, Gender = gender.male, Email = "vincze.erik8@iskola.hu", phoneNumber = "+36208234567", Address = "Gyöngyös, Kossuth utca 107." },
		new Student { id = 128, Name = "Wéber Fanni", attendClass = 8, Gender = gender.female, Email = "weber.fanni8@iskola.hu", phoneNumber = "+36308234568", Address = "Szigetszentmiklós, Ady Endre út 108." },
		new Student { id = 129, Name = "Xavér Gergő", attendClass = 8, Gender = gender.male, Email = "xaver.gergo8@iskola.hu", phoneNumber = "+36208234569", Address = "Pápa, Bajcsy-Zsilinszky út 109." },
		new Student { id = 130, Name = "Yvett Hanna", attendClass = 8, Gender = gender.female, Email = "yvett.hanna8@iskola.hu", phoneNumber = "+36308234570", Address = "Gödöllő, Szent István tér 110." },
		new Student { id = 131, Name = "Zsolt István", attendClass = 8, Gender = gender.male, Email = "zsolt.istvan8@iskola.hu", phoneNumber = "+36208234571", Address = "Dunakeszi, Petőfi utca 111." },
		new Student { id = 132, Name = "Ács Júlia", attendClass = 8, Gender = gender.female, Email = "acs.julia8@iskola.hu", phoneNumber = "+36308234572", Address = "Szentendre, Fő tér 112." },
		new Student { id = 133, Name = "Bán Károly", attendClass = 8, Gender = gender.male, Email = "ban.karoly8@iskola.hu", phoneNumber = "+36208234573", Address = "Vác, Március 15. tér 113." },
		new Student { id = 134, Name = "Csonka Lili", attendClass = 8, Gender = gender.female, Email = "csonka.lili8@iskola.hu", phoneNumber = "+36308234574", Address = "Göd, Rákóczi út 114." },
		new Student { id = 135, Name = "Dombi Máté", attendClass = 8, Gender = gender.male, Email = "dombi.mate8@iskola.hu", phoneNumber = "+36208234575", Address = "Törökbálint, Kossuth utca 115." }
		);

			modelBuilder.Entity<Teacher>().HasData(
		new Teacher { id = 1, Name = "Nagy Béla", Email = "nagy.bela@iskola.hu", phoneNumber = "+36201234567", Adress = "Budapest, Kossuth út 1.", Subject = "Matematika" },
		new Teacher { id = 2, Name = "Kiss Erika", Email = "kiss.erika@iskola.hu", phoneNumber = "+36301234568", Adress = "Debrecen, Piac utca 2.", Subject = "Magyar nyelv" },
		new Teacher { id = 3, Name = "Szabó Gábor", Email = "szabo.gabor@iskola.hu", phoneNumber = "+36201234569", Adress = "Szeged, Fő tér 3.", Subject = "Történelem" },
		new Teacher { id = 4, Name = "Horváth Mariann", Email = "horvath.mariann@iskola.hu", phoneNumber = "+36301234570", Adress = "Pécs, Jakabhegyi út 4.", Subject = "Fizika" },
		new Teacher { id = 5, Name = "Varga István", Email = "varga.istvan@iskola.hu", phoneNumber = "+36201234571", Adress = "Győr, Baross út 5.", Subject = "Kémia" },
		new Teacher { id = 6, Name = "Molnár Judit", Email = "molnar.judit@iskola.hu", phoneNumber = "+36301234572", Adress = "Miskolc, Széchenyi utca 6.", Subject = "Biológia" },
		new Teacher { id = 7, Name = "Farkas Péter", Email = "farkas.peter@iskola.hu", phoneNumber = "+36201234573", Adress = "Nyíregyháza, Kossuth tér 7.", Subject = "Angol nyelv" },
		new Teacher { id = 8, Name = "Kovács Anna", Email = "kovacs.anna@iskola.hu", phoneNumber = "+36301234574", Adress = "Kecskemét, Katona tér 8.", Subject = "Német nyelv" },
		new Teacher { id = 9, Name = "Takács Zoltán", Email = "takacs.zoltan@iskola.hu", phoneNumber = "+36201234575", Adress = "Szombathely, Károlyi utca 9.", Subject = "Informatika" },
		new Teacher { id = 10, Name = "Juhász Eszter", Email = "juhasz.eszter@iskola.hu", phoneNumber = "+36301234576", Adress = "Szolnok, Tiszai út 10.", Subject = "Testnevelés" },
		new Teacher { id = 11, Name = "Balogh Miklós", Email = "balogh.miklos@iskola.hu", phoneNumber = "+36201234577", Adress = "Eger, Dobó tér 11.", Subject = "Földrajz" },
		new Teacher { id = 12, Name = "Papp Ilona", Email = "papp.ilona@iskola.hu", phoneNumber = "+36301234578", Adress = "Tatabánya, Fő utca 12.", Subject = "Művészettörténet" },
		new Teacher { id = 13, Name = "Lakatos Ferenc", Email = "lakatos.ferenc@iskola.hu", phoneNumber = "+36201234579", Adress = "Kaposvár, Berzsenyi utca 13.", Subject = "Filozófia" },
		new Teacher { id = 14, Name = "Gál Gabriella", Email = "gal.gabriella@iskola.hu", phoneNumber = "+36301234580", Adress = "Veszprém, Óváros tér 14.", Subject = "Zene" },
		new Teacher { id = 15, Name = "Rácz András", Email = "racz.andras@iskola.hu", phoneNumber = "+36201234581", Adress = "Békéscsaba, Andrássy út 15.", Subject = "Rajz" },
		new Teacher { id = 16, Name = "Bíró Katalin", Email = "biro.katalin@iskola.hu", phoneNumber = "+36301234582", Adress = "Salgótarján, Rákóczi út 16.", Subject = "Technika" },
		new Teacher { id = 17, Name = "Szűcs László", Email = "szucs.laszlo@iskola.hu", phoneNumber = "+36201234583", Adress = "Dunaújváros, Vasmű út 17.", Subject = "Dráma" },
		new Teacher { id = 18, Name = "Tóth Mónika", Email = "toth.monika@iskola.hu", phoneNumber = "+36301234584", Adress = "Szekszárd, Béla tér 18.", Subject = "Pszichológia" },
		new Teacher { id = 19, Name = "Fehér Tamás", Email = "feher.tamas@iskola.hu", phoneNumber = "+36201234585", Adress = "Érd, Kossuth utca 19.", Subject = "Szociológia" },
		new Teacher { id = 20, Name = "Vörös Zsuzsanna", Email = "voros.zsuzsanna@iskola.hu", phoneNumber = "+36301234586", Adress = "Sopron, Fő tér 20.", Subject = "Gazdaságtan" });


			base.OnModelCreating(modelBuilder);
		}
	}
}
