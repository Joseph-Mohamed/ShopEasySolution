using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ShopEasy.Migrations
{
    /// <inheritdoc />
    public partial class final2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "PostalCode",
                schema: "shop",
                table: "CustomerProfiles",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "City",
                schema: "shop",
                table: "CustomerProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.InsertData(
                schema: "shop",
                table: "CustomerProfiles",
                columns: new[] { "CustomerProfileId", "Address", "City", "CustomerId", "NationalId", "PostalCode" },
                values: new object[,]
                {
                    { 1, "55 Maadi Corniche", "Suez", 1, "31971034637599", "10280" },
                    { 2, "188 Mohandiseen", "Kafr El-Sheikh", 2, "22249035810575", "83841" },
                    { 3, "110 Ramsis St", "Beni Suef", 3, "39524474832258", "17356" },
                    { 4, "70 Ramsis St", "Sohag", 4, "21125086181938", "91518" },
                    { 5, "166 Maadi Corniche", "Mansoura", 5, "24218433684769", "88880" },
                    { 6, "73 El Haram St", "Port Said", 6, "32253153340238", "47733" },
                    { 7, "200 Port Said St", "Minya", 7, "39603209621647", "29382" },
                    { 8, "181 Salah Salem", "Fayoum", 8, "37082663655603", "25381" },
                    { 9, "39 El Galaa St", "Giza", 9, "38520910226014", "54501" },
                    { 10, "88 El Bahr St", "Minya", 10, "36883624519283", "56839" },
                    { 11, "197 Port Said St", "Qena", 11, "35752506203185", "81348" },
                    { 12, "197 El Corniche", "Tanta", 12, "39278722021054", "21390" },
                    { 13, "74 Ramsis St", "Cairo", 13, "38980167733610", "39815" },
                    { 14, "148 El Bahr St", "Alexandria", 14, "39825556582185", "55501" },
                    { 15, "192 Maadi Corniche", "Suez", 15, "37887632423326", "79436" },
                    { 16, "89 El Nil St", "Asyut", 16, "39667455554747", "11521" },
                    { 17, "104 El Galaa St", "Minya", 17, "29513750830367", "13144" },
                    { 18, "147 Ramsis St", "Zagazig", 18, "32154559408026", "59702" },
                    { 19, "22 Mohandiseen", "Asyut", 19, "31949582201783", "30827" },
                    { 20, "81 Port Said St", "Minya", 20, "22363048682914", "12819" },
                    { 21, "101 Maadi Corniche", "Kafr El-Sheikh", 21, "39824046426536", "44517" },
                    { 22, "58 El Nasr St", "Tanta", 22, "29353583382104", "94559" },
                    { 23, "31 El Bahr St", "Mansoura", 23, "25314077861030", "53993" },
                    { 24, "107 El Galaa St", "Tanta", 24, "38991544576385", "18250" },
                    { 25, "45 El Nil St", "Sohag", 25, "38463228130896", "62604" },
                    { 26, "159 El Azhar St", "Asyut", 26, "31397832644826", "17190" },
                    { 27, "102 El Moez St", "Minya", 27, "22735786081760", "73731" },
                    { 28, "60 Mohandiseen", "Beni Suef", 28, "27917248627705", "57516" },
                    { 29, "82 El Bahr St", "Asyut", 29, "29304930612185", "91080" },
                    { 30, "89 Salah Salem", "Zagazig", 30, "38731931567552", "66325" },
                    { 31, "32 El Bahr St", "Giza", 31, "33412105071366", "36965" },
                    { 32, "196 El Azhar St", "Alexandria", 32, "22136226778365", "10994" },
                    { 33, "15 El Corniche", "Luxor", 33, "23161775570285", "95359" },
                    { 34, "165 El Haram St", "Shibin El-Kom", 34, "29681179748093", "43406" },
                    { 35, "69 El Corniche", "Minya", 35, "34539484548892", "13345" },
                    { 36, "68 Ramsis St", "Kafr El-Sheikh", 36, "25705484333783", "71766" },
                    { 37, "31 Mohandiseen", "Aswan", 37, "36086221191616", "92451" },
                    { 38, "24 El Galaa St", "Shibin El-Kom", 38, "26383131335009", "84912" },
                    { 39, "154 El Nil St", "Port Said", 39, "27137165351891", "16345" },
                    { 40, "147 El Galaa St", "Port Said", 40, "39450358572723", "28678" },
                    { 41, "49 Mohandiseen", "Mansoura", 41, "27123006779859", "26067" },
                    { 42, "111 Port Said St", "Zagazig", 42, "39960004534547", "75336" },
                    { 43, "77 Salah Salem", "Aswan", 43, "26263011479086", "98219" },
                    { 44, "9 El Nil St", "Minya", 44, "29952074182208", "22147" },
                    { 45, "27 El Azhar St", "Tanta", 45, "23490864956029", "43844" },
                    { 46, "52 Mohandiseen", "Damanhour", 46, "22235390414463", "47168" },
                    { 47, "94 Salah Salem", "Beni Suef", 47, "22190885578646", "79997" },
                    { 48, "106 Maadi Corniche", "Port Said", 48, "36074952121565", "22252" },
                    { 49, "16 El Corniche", "Minya", 49, "32748006824795", "93411" },
                    { 50, "107 El Corniche", "Ismailia", 50, "27389245482479", "71595" },
                    { 51, "195 Salah Salem", "Fayoum", 51, "21071880515933", "41497" },
                    { 52, "112 El Haram St", "Luxor", 52, "26404274376017", "47568" },
                    { 53, "121 Maadi Corniche", "Kafr El-Sheikh", 53, "25819431802847", "94272" },
                    { 54, "167 El Moez St", "Beni Suef", 54, "39992106062339", "51400" },
                    { 55, "141 El Haram St", "Damanhour", 55, "27494993127770", "60278" },
                    { 56, "176 El Nasr St", "Mansoura", 56, "24902707769446", "29307" },
                    { 57, "171 El Obour Bldg", "Minya", 57, "23513141670636", "98475" },
                    { 58, "104 El Obour Bldg", "Kafr El-Sheikh", 58, "38813196681199", "39309" },
                    { 59, "71 El Bahr St", "Zagazig", 59, "33095999401425", "70580" },
                    { 60, "109 El Haram St", "Kafr El-Sheikh", 60, "31041462905156", "97034" },
                    { 61, "52 El Nil St", "Mansoura", 61, "39643729624785", "93470" },
                    { 62, "169 El Azhar St", "Kafr El-Sheikh", 62, "33043201658985", "14423" },
                    { 63, "189 El Obour Bldg", "Zagazig", 63, "38561090204750", "75568" },
                    { 64, "148 El Azhar St", "Qena", 64, "29823215299951", "50121" },
                    { 65, "143 El Nil St", "Kafr El-Sheikh", 65, "22844093650002", "59250" },
                    { 66, "138 El Azhar St", "Fayoum", 66, "32164607038344", "68734" },
                    { 67, "132 Port Said St", "Shibin El-Kom", 67, "38305069599704", "48761" },
                    { 68, "90 Port Said St", "Beni Suef", 68, "22433852838503", "62330" },
                    { 69, "94 El Bahr St", "Tanta", 69, "31572819721240", "24635" },
                    { 70, "6 El Corniche", "Cairo", 70, "32519365598042", "70497" },
                    { 71, "10 El Nil St", "Damanhour", 71, "37714506286094", "19987" },
                    { 72, "104 El Nasr St", "Ismailia", 72, "31550496499701", "39611" },
                    { 73, "70 Maadi Corniche", "Kafr El-Sheikh", 73, "29058542831081", "67712" },
                    { 74, "96 Salah Salem", "Mansoura", 74, "21906130523252", "57661" },
                    { 75, "169 El Nil St", "Fayoum", 75, "24206705013289", "63834" },
                    { 76, "177 El Bahr St", "Port Said", 76, "23710268388348", "41070" },
                    { 77, "197 El Nil St", "Cairo", 77, "27646229260367", "54235" },
                    { 78, "28 El Nasr St", "Giza", 78, "37885136313505", "53159" },
                    { 79, "93 El Bahr St", "Suez", 79, "32347286212794", "34359" },
                    { 80, "199 El Galaa St", "Ismailia", 80, "32171392412557", "11640" },
                    { 81, "191 El Galaa St", "Aswan", 81, "26873334334547", "80985" },
                    { 82, "86 El Galaa St", "Zagazig", 82, "23818995685139", "10179" },
                    { 83, "91 El Nasr St", "Fayoum", 83, "31643758231568", "66712" },
                    { 84, "115 Mohandiseen", "Zagazig", 84, "37037624956688", "52467" },
                    { 85, "58 Ramsis St", "Qena", 85, "39580204019853", "57584" },
                    { 86, "26 Maadi Corniche", "Cairo", 86, "39018881425336", "32060" },
                    { 87, "25 El Bahr St", "Kafr El-Sheikh", 87, "23008700436667", "93001" },
                    { 88, "191 El Galaa St", "Sohag", 88, "25407070454254", "45788" },
                    { 89, "87 El Nil St", "Minya", 89, "23679150482505", "13217" },
                    { 90, "144 El Moez St", "Beni Suef", 90, "35115186858397", "94714" },
                    { 91, "162 Port Said St", "Giza", 91, "21114296041814", "72127" },
                    { 92, "182 El Nasr St", "Mansoura", 92, "32385936849500", "22823" },
                    { 93, "172 El Nasr St", "Luxor", 93, "21585163978246", "22953" },
                    { 94, "161 El Nasr St", "Zagazig", 94, "39488917220738", "12186" },
                    { 95, "147 El Obour Bldg", "Port Said", 95, "24505663243711", "71505" },
                    { 96, "69 El Bahr St", "Qena", 96, "28505104932462", "16038" },
                    { 97, "195 Salah Salem", "Fayoum", 97, "24827664008540", "13491" },
                    { 98, "116 El Obour Bldg", "Tanta", 98, "38975149529807", "30922" },
                    { 99, "56 El Galaa St", "Cairo", 99, "36269596775837", "22420" },
                    { 100, "61 El Azhar St", "Mansoura", 100, "39187418226476", "91035" },
                    { 101, "99 El Nasr St", "Giza", 101, "23482857392957", "62143" },
                    { 102, "56 El Moez St", "Cairo", 102, "38366009377171", "49722" },
                    { 103, "126 Mohandiseen", "Zagazig", 103, "38653362634955", "98484" },
                    { 104, "156 El Moez St", "Ismailia", 104, "35526810733851", "34923" },
                    { 105, "128 El Haram St", "Ismailia", 105, "29713211327276", "37222" },
                    { 106, "105 El Nil St", "Beni Suef", 106, "38484782707411", "34084" },
                    { 107, "134 Ramsis St", "Luxor", 107, "28437660130451", "53181" },
                    { 108, "127 El Tahrir Sq", "Luxor", 108, "23636287415224", "64230" },
                    { 109, "104 El Bahr St", "Shibin El-Kom", 109, "25511585532953", "90626" },
                    { 110, "152 El Corniche", "Cairo", 110, "38274410451992", "93083" },
                    { 111, "116 El Haram St", "Minya", 111, "33193506859371", "39204" },
                    { 112, "10 El Nil St", "Cairo", 112, "29847832943254", "80185" },
                    { 113, "148 El Tahrir Sq", "Fayoum", 113, "36011477635391", "68157" },
                    { 114, "30 Port Said St", "Suez", 114, "39277242968576", "57869" },
                    { 115, "71 Ramsis St", "Beni Suef", 115, "37583166474525", "88068" },
                    { 116, "121 El Nil St", "Fayoum", 116, "32446397063864", "16434" },
                    { 117, "114 Ramsis St", "Aswan", 117, "37844977421024", "13641" },
                    { 118, "65 El Azhar St", "Sohag", 118, "26516255343765", "12897" },
                    { 119, "198 El Azhar St", "Minya", 119, "33340972805781", "51661" },
                    { 120, "11 El Nil St", "Sohag", 120, "33201419171452", "80654" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 51);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 52);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 53);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 54);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 55);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 56);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 57);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 58);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 59);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 60);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 61);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 62);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 63);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 64);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 65);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 66);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 67);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 68);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 69);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 70);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 71);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 72);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 73);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 74);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 75);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 76);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 77);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 78);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 79);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 80);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 81);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 82);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 83);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 84);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 85);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 86);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 87);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 88);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 89);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 90);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 91);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 92);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 93);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 94);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 95);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 96);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 97);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 98);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 99);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 100);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 104);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 105);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 106);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 107);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 108);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 109);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 110);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 111);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 112);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 113);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 114);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 115);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 116);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 117);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 118);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 119);

            migrationBuilder.DeleteData(
                schema: "shop",
                table: "CustomerProfiles",
                keyColumn: "CustomerProfileId",
                keyValue: 120);

            migrationBuilder.AlterColumn<string>(
                name: "PostalCode",
                schema: "shop",
                table: "CustomerProfiles",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "City",
                schema: "shop",
                table: "CustomerProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);
        }
    }
}
