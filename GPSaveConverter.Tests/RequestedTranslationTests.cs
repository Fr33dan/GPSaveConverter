using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Xunit;
using GPSaveConverter.Library;
using Outcome = GPSaveConverter.Library.TranslationSimulator.Outcome;
using XboxFile = GPSaveConverter.Library.TranslationSimulator.XboxFile;

namespace GPSaveConverter.Tests
{
    /// <summary>
    /// Translations written for games people asked about, checked against the file tables they posted.
    /// The issue number is on each game. These also pin down how the matching behaves on real names.
    /// Each game's translations are read from Fixtures\RequestedTranslations, a Game Profile file
    /// in the form File > Load Game Profile accepts, so the text given to a user is the text tested.
    /// </summary>
    public class RequestedTranslationTests
    {
        private static IList<FileTranslation> Profile(string game)
        {
            string file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fixtures", "RequestedTranslations", game + ".json");
            return JsonSerializer.Deserialize<GameInfo>(File.ReadAllText(file)).FileTranslations;
        }

        [Theory]
        [InlineData("Persona3Portable")]
        [InlineData("RoadCraft")]
        [InlineData("Palworld")]
        [InlineData("Disgaea4Complete")]
        [InlineData("LikeADragonInfiniteWealth")]
        [InlineData("GenerationZero")]
        [InlineData("FinalFantasyVIIRemakeIntergrade")]
        [InlineData("HogwartsLegacy")]
        [InlineData("HellbladeSenuasSacrifice")]
        [InlineData("Gears5")]
        [InlineData("CallOfTheWildTheAngler")]
        [InlineData("TheAlters")]
        [InlineData("Dirt5")]
        [InlineData("LordsOfTheFallen")]
        [InlineData("ManorLords")]
        [InlineData("EiyudenChronicleRising")]
        [InlineData("Control")]
        [InlineData("MountAndBladeIIBannerlord")]
        [InlineData("ReturnToMonkeyIsland")]
        [InlineData("DeathStranding")]
        [InlineData("Persona4Golden")]
        [InlineData("TCGCardShopSimulator")]
        [InlineData("ResidentEvilVillage")]
        [InlineData("ResidentEvil2")]
        [InlineData("ResidentEvil7")]
        [InlineData("CallOfDuty")]
        [InlineData("DeathStrandingDirectorsCut")]
        [InlineData("PlateUp")]
        [InlineData("RogueTrader")]
        [InlineData("FinalFantasyResonanceDemo")]
        [InlineData("Cyberpunk2077")]
        [InlineData("WellDweller")]
        [InlineData("PalworldEveryWorld")]
        [InlineData("Witcher3")]
        [InlineData("KingdomHeartsHD1525")]
        [InlineData("TerribleLizards")]
        [InlineData("EscapeTheBackrooms")]
        [InlineData("LikeADragonPirateYakuza")]
        [InlineData("TheOutlastTrials")]
        [InlineData("Battletoads")]
        [InlineData("StateOfDecay2")]
        [InlineData("PowerWashSimulator2")]
        [InlineData("StarWarsBattlefront")]
        [InlineData("BallXPit")]
        [InlineData("Banishers")]
        [InlineData("KnightsOfTheOldRepublic")]
        [InlineData("KingdomComeDeliveranceII")]
        [InlineData("TotallyReliableDeliveryService")]
        [InlineData("TheOuterWorlds2")]
        [InlineData("DoomTheDarkAges")]
        [InlineData("ShadowOfTheTombRaider")]
        [InlineData("ToxicCommando")]
        [InlineData("HollowKnightSilksong")]
        [InlineData("OriAndTheWillOfTheWisps")]
        [InlineData("DuneAwakening")]
        [InlineData("FinalFantasyVIIRebirth")]
        [InlineData("Dredge")]
        [InlineData("Brotato")]
        [InlineData("007FirstLight")]
        [InlineData("SouthOfMidnight")]
        [InlineData("Deathloop")]
        [InlineData("SengokuDynasty")]
        [InlineData("TwoPointHospital")]
        [InlineData("PowerRangersBattleForTheGrid")]
        [InlineData("Astroneer")]
        [InlineData("Frostpunk2")]
        [InlineData("ForTheKingII")]
        public void Profile_PassesTheLibraryChecks(string game)
        {
            foreach (FileTranslation translation in Profile(game))
            {
                string problem = translation.FindProblem();
                Assert.True(problem == null, problem);
            }
        }

        private static FileTranslation Translation(string containerName1, string containerName2, string xboxFileID, string nonXboxFilename, params string[] namedRegexGroups)
        {
            return new FileTranslation
            {
                ContainerName1 = containerName1,
                ContainerName2 = containerName2,
                XboxFileID = xboxFileID,
                NonXboxFilename = nonXboxFilename,
                NamedRegexGroups = namedRegexGroups
            };
        }

        #region Persona 3 Portable (#168, #48)

        private static TranslationSimulator Persona3Portable()
        {
            IList<FileTranslation> translations = Profile("Persona3Portable");
            var xboxFiles = new[]
            {
                new XboxFile("P3P.ini", "", "progress"),
                new XboxFile("P3PSAVE0001.BIN", "", "progress"),
                new XboxFile("P3PSAVE0001.BINslot", "", "progress"),
                new XboxFile("P3PSAVE0002.BIN", "", "progress"),
                new XboxFile("P3PSAVE0002.BINslot", "", "progress"),
                new XboxFile("P3PSAVE0003.BIN", "", "progress"),
                new XboxFile("P3PSAVE0003.BINslot", "", "progress")
            };
            var nonXboxFiles = new[] { "P3PSAVE0001.BIN", "P3PSAVE0001.BINslot", "P3PSAVE0002.BIN", "P3PSAVE0002.BINslot", "P3PSAVE0099.BIN", "P3PSAVE0099.BINslot" };
            return new TranslationSimulator(translations, xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("P3PSAVE0001.BIN")]
        [InlineData("P3PSAVE0001.BINslot")]
        [InlineData("P3PSAVE0002.BIN")]
        [InlineData("P3PSAVE0002.BINslot")]
        public void Persona3Portable_SaveOnBothSides_MapsBothWays(string name)
        {
            TranslationSimulator game = Persona3Portable();

            var toNonXbox = game.ToNonXbox(new XboxFile(name, "", "progress"));
            var toXbox = game.ToXbox(name);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(name, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(name, toXbox.XboxFile.ContainerName1);
            Assert.Equal("progress", toXbox.XboxFile.FileID);
        }

        [Theory]
        [InlineData("P3PSAVE0003.BIN")]
        [InlineData("P3PSAVE0003.BINslot")]
        [InlineData("P3P.ini")]
        public void Persona3Portable_XboxOnlyFile_IsCreatedUnderTheSameName(string name)
        {
            var result = Persona3Portable().ToNonXbox(new XboxFile(name, "", "progress"));

            Assert.Equal(Outcome.NewFile, result.Outcome);
            Assert.Equal(name, result.PathOnDisk);
        }

        [Fact]
        public void Persona3Portable_SlotWithNoXboxContainer_CannotBeCopiedToXbox()
        {
            Assert.Equal(Outcome.NoContainer, Persona3Portable().ToXbox("P3PSAVE0099.BIN").Outcome);
        }

        [Theory]
        [InlineData("P3PSAVE0001.BIN")]
        [InlineData("P3PSAVE0001.BINslot")]
        public void Persona3Portable_NewTranslationFromTheEditorWithTwoFieldsChanged_MapsBothWays(string name)
        {
            // The shortest fix to describe: press +, set the blob ID to "progress", clear Container Name 2.
            FileTranslation fromEditor = FileTranslation.getDefaultInstance();
            fromEditor.XboxFileID = "progress";
            fromEditor.ContainerName2 = "";
            var game = new TranslationSimulator(new[] { fromEditor }, new[] { new XboxFile(name, "", "progress") }, new[] { name });

            Assert.Equal(Outcome.ExistingFile, game.ToNonXbox(new XboxFile(name, "", "progress")).Outcome);
            Assert.Equal(Outcome.ExistingFile, game.ToXbox(name).Outcome);
        }

        #endregion

        #region RoadCraft (#164)

        private static readonly string[] RoadCraftSaveFiles =
        {
            "CompleteSave", "rb_map_01_storm_preparation", "rb_map_01_storm_preparation_extrusion", "rb_map_01_storm_preparation_fog_of_war",
            "rb_map_01_storm_preparation_fog_of_war_tile_grid", "rb_map_01_storm_preparation_terraforming", "rb_map_01_storm_preparation_terrain_deform", "screen_shot"
        };

        private static TranslationSimulator RoadCraft()
        {
            IList<FileTranslation> translations = Profile("RoadCraft");
            var xboxFiles = RoadCraftSaveFiles.Concat(new[] { "CompleteSaveBackup", "rb_map_01_storm_preparation_extrusion_tile_grid" })
                                              .Select(f => new XboxFile("MainSave", "MainSave", "save\\SLOT_0/" + f))
                                              .Concat(new[] { new XboxFile("MainConfig", "MainConfig", "config\\user_profile.cfg") })
                                              .ToArray();
            var nonXboxFiles = RoadCraftSaveFiles.Concat(new[] { "rb_map_01_storm_preparation_terraforming_tile_grid" }).OrderBy(f => f, System.StringComparer.Ordinal).Select(f => "SLOT_0\\" + f).ToArray();
            return new TranslationSimulator(translations, xboxFiles, nonXboxFiles);
        }

        [Fact]
        public void RoadCraft_XboxToNonXbox_EverySharedFileMapsToItsOwnName()
        {
            TranslationSimulator game = RoadCraft();

            foreach (string file in RoadCraftSaveFiles)
            {
                var result = game.ToNonXbox(new XboxFile("MainSave", "MainSave", "save\\SLOT_0/" + file));

                Assert.Equal(Outcome.ExistingFile, result.Outcome);
                Assert.Equal("SLOT_0\\" + file, result.RelativePath);
            }
        }

        [Theory]
        [InlineData("CompleteSaveBackup")]
        [InlineData("rb_map_01_storm_preparation_extrusion_tile_grid")]
        public void RoadCraft_XboxToNonXbox_XboxOnlyFileIsCreatedInTheSlotFolder(string file)
        {
            var result = RoadCraft().ToNonXbox(new XboxFile("MainSave", "MainSave", "save\\SLOT_0/" + file));

            Assert.Equal(Outcome.NewFile, result.Outcome);
            Assert.Equal("SLOT_0\\" + file, result.PathOnDisk);
        }

        [Fact]
        public void RoadCraft_NonXboxToXbox_FindsTheFileDespiteTheBackslashInItsID()
        {
            // The Xbox file ID holds a backslash, written "\\" in the translation. This used to miss the
            // existing file and add a second one under a wrong name.
            var result = RoadCraft().ToXbox("SLOT_0\\CompleteSave");

            Assert.Equal(Outcome.ExistingFile, result.Outcome);
            Assert.Equal("save\\SLOT_0/CompleteSave", result.XboxFile.FileID);
        }

        [Fact]
        public void RoadCraft_NonXboxToXbox_SteamOnlyFileWouldBeAddedUnderTheRightID()
        {
            var result = RoadCraft().ToXbox("SLOT_0\\rb_map_01_storm_preparation_terraforming_tile_grid");

            Assert.Equal(Outcome.NewFile, result.Outcome);
            Assert.Equal("save\\SLOT_0/rb_map_01_storm_preparation_terraforming_tile_grid", result.NewFileID);
        }

        #endregion

        #region Disgaea 4 Complete+ (#150)

        private const string Disgaea4Container2 = "Disgaea 4 Complete+";

        private static TranslationSimulator Disgaea4()
        {
            var xboxFiles = new[] { "save.001", "save.002", "save.003", "save.004", "save.005", "save.lst" }
                .Select(c => new XboxFile(c, Disgaea4Container2, "data"))
                .Concat(new[] { new XboxFile("SystemSave", "SystemSave", "data") })
                .ToArray();
            var nonXboxFiles = new[] { "Save_002.sav", "Save_003.sav", "Save_004.sav", "Save_005.sav", "Save_006.sav", "steam_autocloud.vdf", "SystemSave.sav" };
            return new TranslationSimulator(Profile("Disgaea4Complete"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("002")]
        [InlineData("003")]
        [InlineData("004")]
        [InlineData("005")]
        public void Disgaea4_SaveOnBothSides_MapsBothWaysByNumber(string slot)
        {
            TranslationSimulator game = Disgaea4();

            var toNonXbox = game.ToNonXbox(new XboxFile("save." + slot, Disgaea4Container2, "data"));
            var toXbox = game.ToXbox("Save_" + slot + ".sav");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("Save_" + slot + ".sav", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("save." + slot, toXbox.XboxFile.ContainerName1);
        }

        [Fact]
        public void Disgaea4_SystemSave_MapsBothWays()
        {
            TranslationSimulator game = Disgaea4();

            Assert.Equal("SystemSave.sav", game.ToNonXbox(new XboxFile("SystemSave", "SystemSave", "data")).RelativePath);
            Assert.Equal("SystemSave", game.ToXbox("SystemSave.sav").XboxFile.ContainerName1);
        }

        [Fact]
        public void Disgaea4_XboxOnlySave_IsCreatedUnderTheSameNumber()
        {
            var result = Disgaea4().ToNonXbox(new XboxFile("save.001", Disgaea4Container2, "data"));

            Assert.Equal(Outcome.NewFile, result.Outcome);
            Assert.Equal("Save_001.sav", result.PathOnDisk);
        }

        [Theory]
        [InlineData("save.lst")]
        public void Disgaea4_SaveList_IsLeftAlone(string container)
        {
            Assert.Equal(Outcome.NoTranslation, Disgaea4().ToNonXbox(new XboxFile(container, Disgaea4Container2, "data")).Outcome);
        }

        [Fact]
        public void Disgaea4_SteamOnlyFiles_AreNotSentToXbox()
        {
            TranslationSimulator game = Disgaea4();

            Assert.Equal(Outcome.NoContainer, game.ToXbox("Save_006.sav").Outcome);
            Assert.Equal(Outcome.NoTranslation, game.ToXbox("steam_autocloud.vdf").Outcome);
        }

        [Fact]
        public void Disgaea4_PlusSignTypedAsIs_NeverMatchesTheContainer()
        {
            // "+" means "one or more of the previous character" in a pattern, so the container name
            // typed as it is shown matches nothing. It has to be written "Complete\+".
            var typedAsShown = new[] { Translation("save.${Slot}", Disgaea4Container2, "data", "Save_${Slot}.sav", "(?<Slot>[0-9]{3})") };
            var game = new TranslationSimulator(typedAsShown, new[] { new XboxFile("save.002", Disgaea4Container2, "data") }, new[] { "Save_002.sav" });

            Assert.Equal(Outcome.NoTranslation, game.ToNonXbox(new XboxFile("save.002", Disgaea4Container2, "data")).Outcome);
            Assert.Equal(Outcome.NoContainer, game.ToXbox("Save_002.sav").Outcome);
        }

        #endregion

        #region Like a Dragon: Infinite Wealth (#145)

        private const string InfiniteWealthSave001 = "5802100a19b60000bac801008f0010050505040401141300000000000000021723220000000000000000000000000100";
        private const string InfiniteWealthSave002 = "5802362d6f2d04005aca7206280017050e0104010a150c09000000000000170324070500000000000000000101010100";

        private static TranslationSimulator InfiniteWealth()
        {
            // Container Name 2 is a long value that differs for every save.
            var slots = new Dictionary<string, string>
            {
                { "save001", InfiniteWealthSave001 },
                { "save002", InfiniteWealthSave002 },
                { "save003", "5802342cef3d04000a2cda0595006604630504040614010c15090a0d1300020423170724050306220000010100000100" },
                { "save031", "5802342cf03d04000a2cda0595006604630504040614010c15090a0d1300020423170724050306220000010100000100" },
                { "save032", "5802352cda2104005aa2d8047200de030e0204010a15090c000000000000170324050700000000000000000101010100" },
                { "save033", "5802342c0a3d0400da33da056d000000630504041406130d000000000000022304220600000000000000000100000100" }
            };
            var xboxFiles = slots.SelectMany(s => new[] { new XboxFile("save/" + s.Key + "/data.sav", s.Value, "data"), new XboxFile("save/" + s.Key + "/data.sav", s.Value, "icon") })
                                 .Concat(new[] { new XboxFile("save/system/data.sys", "displayName", "data") })
                                 .ToArray();
            var nonXboxFiles = new[]
            {
                "steam_autocloud.vdf", "save001\\data.sav", "save001\\save001_icon0.dds", "save031\\data.sav", "save031\\save031_icon0.dds",
                "save032\\data.sav", "save032\\save032_icon0.dds", "system\\data.sys"
            };
            return new TranslationSimulator(Profile("LikeADragonInfiniteWealth"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("save/save001/data.sav", InfiniteWealthSave001, "data", "save001\\data.sav")]
        [InlineData("save/save001/data.sav", InfiniteWealthSave001, "icon", "save001\\save001_icon0.dds")]
        [InlineData("save/system/data.sys", "displayName", "data", "system\\data.sys")]
        public void InfiniteWealth_FileOnBothSides_MapsBothWays(string container1, string container2, string fileID, string steamPath)
        {
            TranslationSimulator game = InfiniteWealth();

            var toNonXbox = game.ToNonXbox(new XboxFile(container1, container2, fileID));
            var toXbox = game.ToXbox(steamPath);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(steamPath, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(container1, toXbox.XboxFile.ContainerName1);
            Assert.Equal(fileID, toXbox.XboxFile.FileID);
        }

        [Theory]
        [InlineData("data", "save002\\data.sav")]
        [InlineData("icon", "save002\\save002_icon0.dds")]
        public void InfiniteWealth_XboxOnlySlot_IsCreatedInItsOwnFolder(string fileID, string expectedPath)
        {
            var result = InfiniteWealth().ToNonXbox(new XboxFile("save/save002/data.sav", InfiniteWealthSave002, fileID));

            Assert.Equal(Outcome.NewFile, result.Outcome);
            Assert.Equal(expectedPath, result.PathOnDisk);
        }

        [Theory]
        [InlineData("save031\\data.sav", "save/save031/data.sav", "data")]
        [InlineData("save032\\save032_icon0.dds", "save/save032/data.sav", "icon")]
        public void InfiniteWealth_HigherSlots_MapToTheirOwnContainer(string steamPath, string container1, string fileID)
        {
            var result = InfiniteWealth().ToXbox(steamPath);

            Assert.Equal(Outcome.ExistingFile, result.Outcome);
            Assert.Equal(container1, result.XboxFile.ContainerName1);
            Assert.Equal(fileID, result.XboxFile.FileID);
        }

        [Fact]
        public void InfiniteWealth_SlotWithNoXboxContainer_CannotBeCopiedToXbox()
        {
            // Not in the posted tables: a slot saved only on Steam.
            Assert.Equal(Outcome.NoContainer, InfiniteWealth().ToXbox("save050\\data.sav").Outcome);
        }

        #endregion

        #region Generation Zero (#144)

        private static TranslationSimulator GenerationZero()
        {
            var xboxFiles = new[] { new XboxFile("GenerationZero", "GenerationZero", "savegame") };
            var nonXboxFiles = new[] { "savegame", "savegame.bac", "steam_autocloud.vdf" };
            return new TranslationSimulator(Profile("GenerationZero"), xboxFiles, nonXboxFiles);
        }

        [Fact]
        public void GenerationZero_SaveGame_MapsBothWays()
        {
            TranslationSimulator game = GenerationZero();

            var toNonXbox = game.ToNonXbox(new XboxFile("GenerationZero", "GenerationZero", "savegame"));
            var toXbox = game.ToXbox("savegame");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("savegame", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("savegame", toXbox.XboxFile.FileID);
        }

        [Theory]
        [InlineData("savegame.bac")]
        [InlineData("steam_autocloud.vdf")]
        public void GenerationZero_OtherSteamFiles_AreNotSentToXbox(string file)
        {
            Assert.Equal(Outcome.NoTranslation, GenerationZero().ToXbox(file).Outcome);
        }

        #endregion

        #region Palworld (#181)

        private const string PalworldXboxWorld = "04BDF4C0422948D9B8A856BF4F981A91";
        private const string PalworldSteamWorld = "9FD2FB8F42EF417C4C03F590F9B3C655";
        private const string PalworldPlayer = "00000000000000000000000000000001";

        private static TranslationSimulator Palworld()
        {
            IList<FileTranslation> translations = Profile("Palworld");
            var xboxFiles = new[] { "-Level-01", "-LevelMeta", "-LocalData", "-Players-" + PalworldPlayer, "-WorldOption" }
                .Select(c => new XboxFile(PalworldXboxWorld + c, PalworldXboxWorld + c, "Data"))
                .Concat(new[]
                {
                    new XboxFile("F2F795A1B1DE4C038CD1273AD72EF11A-LocalData", "F2F795A1B1DE4C038CD1273AD72EF11A-LocalData", "Data"),
                    new XboxFile("GDKBackupTimestamps", "GDKBackupTimestamps", "Data"),
                    new XboxFile("UserOption", "UserOption", "Data")
                })
                .ToArray();
            var nonXboxFiles = new[]
            {
                "GlobalPalStorage.sav",
                PalworldSteamWorld + "\\Level01.sav",
                PalworldSteamWorld + "\\LevelMeta.sav",
                PalworldSteamWorld + "\\LocalData.sav",
                PalworldSteamWorld + "\\WorldOption.sav",
                PalworldSteamWorld + "\\Players\\" + PalworldPlayer + ".sav"
            };
            return new TranslationSimulator(translations, xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("-Level-01", "\\Level01.sav")]
        [InlineData("-LevelMeta", "\\LevelMeta.sav")]
        [InlineData("-LocalData", "\\LocalData.sav")]
        [InlineData("-WorldOption", "\\WorldOption.sav")]
        [InlineData("-Players-" + PalworldPlayer, "\\Players\\" + PalworldPlayer + ".sav")]
        public void Palworld_WorldFile_MapsBothWays(string containerSuffix, string steamSuffix)
        {
            TranslationSimulator game = Palworld();
            string container = PalworldXboxWorld + containerSuffix;
            string steamPath = PalworldSteamWorld + steamSuffix;

            var toNonXbox = game.ToNonXbox(new XboxFile(container, container, "Data"));
            var toXbox = game.ToXbox(steamPath);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(steamPath, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(container, toXbox.XboxFile.ContainerName1);
        }

        [Theory]
        [InlineData("F2F795A1B1DE4C038CD1273AD72EF11A-LocalData")]
        [InlineData("GDKBackupTimestamps")]
        [InlineData("UserOption")]
        public void Palworld_FilesOutsideTheWorld_AreLeftAlone(string container)
        {
            Assert.Equal(Outcome.NoTranslation, Palworld().ToNonXbox(new XboxFile(container, container, "Data")).Outcome);
        }

        [Fact]
        public void Palworld_FileNameWithoutItsFolder_OnlyMatchesFromTheXboxSide()
        {
            // What the reporter saw: a translation naming just "Level01.sav" finds the Steam file when
            // starting from Xbox, because that lookup is not anchored, but never matches starting from Steam.
            var translations = new[] { Translation(PalworldXboxWorld + "-Level-01", PalworldXboxWorld + "-Level-01", "Data", "Level01.sav") };
            var game = new TranslationSimulator(translations, new[] { new XboxFile(PalworldXboxWorld + "-Level-01", PalworldXboxWorld + "-Level-01", "Data") }, new[] { PalworldSteamWorld + "\\Level01.sav" });

            Assert.Equal(Outcome.ExistingFile, game.ToNonXbox(new XboxFile(PalworldXboxWorld + "-Level-01", PalworldXboxWorld + "-Level-01", "Data")).Outcome);
            Assert.Equal(Outcome.NoTranslation, game.ToXbox(PalworldSteamWorld + "\\Level01.sav").Outcome);
        }

        #endregion

        #region Final Fantasy VII Remake Intergrade (#180, #354)

        // Taken out of testing after #298. The Game Pass version called a save copied from Steam
        // corrupted, and with ff7remakecommon.sav copied too it did not reach its main menu. A warning
        // covers that direction. Staged again for #354, which copies the other way, from Game Pass to
        // Steam, which nobody has tried. The save folder now names the Steam account's folder, so the
        // tool lists it as a profile and the paths start at the save files.
        //
        // Taken out of testing again after #354. A user copied from Game Pass to Steam with it, and the
        // Steam version showed the copied saves with nonsense in them and would not load them. The tests
        // stay as the record of what was checked.

        private static TranslationSimulator FinalFantasyVIIRemake()
        {
            // The Xbox table as pasted in the issue: a container for each of fourteen slots, and one more.
            var xboxFiles = Enumerable.Range(0, 14).Select(slot => "ff7remake" + slot.ToString("D3")).Concat(new[] { "ff7remakecommon" })
                                      .Select(container => new XboxFile(container, container, "Data")).ToArray();

            // The Steam files in the reporter's screenshot. The list went on below what it shows.
            var nonXboxFiles = Enumerable.Range(0, 8).Select(slot => "ff7remake" + slot.ToString("D3") + ".sav")
                                         .Concat(new[] { "ff7remakecommon.sav", "ff7remakedevice.sav", "ff7remakeplus000.sav" }).ToArray();

            return new TranslationSimulator(Profile("FinalFantasyVIIRemakeIntergrade"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("000")]
        [InlineData("003")]
        [InlineData("007")]
        [InlineData("common")]
        public void FinalFantasyVIIRemake_SaveOnBothSides_MapsBothWays(string slot)
        {
            TranslationSimulator game = FinalFantasyVIIRemake();

            var toNonXbox = game.ToNonXbox(new XboxFile("ff7remake" + slot, "ff7remake" + slot, "Data"));
            var toXbox = game.ToXbox("ff7remake" + slot + ".sav");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("ff7remake" + slot + ".sav", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("ff7remake" + slot + " | ff7remake" + slot + " | Data", toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("008")]
        [InlineData("013")]
        public void FinalFantasyVIIRemake_XboxOnlySlot_IsCreatedUnderTheSameNumber(string slot)
        {
            var toNonXbox = FinalFantasyVIIRemake().ToNonXbox(new XboxFile("ff7remake" + slot, "ff7remake" + slot, "Data"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal("ff7remake" + slot + ".sav", toNonXbox.RelativePath);
        }

        private static TranslationSimulator FinalFantasyVIIRemakeFromGamePass()
        {
            // The tables posted in #354, from v.0.4.17, with the Steam account's folder taken off the
            // front of each path: the save location now ends in that folder. The Steam version has not
            // saved in a slot yet, only its common and device files.
            var xboxFiles = new[] { "ff7remake000", "ff7remake001", "ff7remake002", "ff7remakecommon" }
                                      .Select(container => new XboxFile(container, container, "Data")).ToArray();
            var nonXboxFiles = new[] { "ff7remakecommon.sav", "ff7remakedevice.sav", "steam_autocloud.vdf" };

            return new TranslationSimulator(Profile("FinalFantasyVIIRemakeIntergrade"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("000")]
        [InlineData("001")]
        [InlineData("002")]
        public void FinalFantasyVIIRemake_FromGamePass_SlotBecomesANewSteamFile(string slot)
        {
            var toNonXbox = FinalFantasyVIIRemakeFromGamePass().ToNonXbox(new XboxFile("ff7remake" + slot, "ff7remake" + slot, "Data"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal("ff7remake" + slot + ".sav", toNonXbox.RelativePath);
        }

        [Fact]
        public void FinalFantasyVIIRemake_FromGamePass_CommonReplacesTheSteamOne()
        {
            var toNonXbox = FinalFantasyVIIRemakeFromGamePass().ToNonXbox(new XboxFile("ff7remakecommon", "ff7remakecommon", "Data"));

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("ff7remakecommon.sav", toNonXbox.RelativePath);
        }

        [Theory]
        [InlineData("ff7remakedevice.sav")]
        [InlineData("steam_autocloud.vdf")]
        public void FinalFantasyVIIRemake_FromGamePass_OtherSteamFilesAreNotCovered(string file)
        {
            Assert.Equal(Outcome.NoTranslation, FinalFantasyVIIRemakeFromGamePass().ToXbox(file).Outcome);
        }

        [Fact]
        public void FinalFantasyVIIRemake_DotInTheName_IsNotAnyCharacter()
        {
            Assert.Equal(Outcome.NoTranslation, FinalFantasyVIIRemakeFromGamePass().ToXbox("ff7remakecommonxsav").Outcome);
        }

        [Theory]
        [InlineData("ff7remakedevice.sav")]
        [InlineData("ff7remakeplus000.sav")]
        public void FinalFantasyVIIRemake_DeviceAndPlusFiles_AreLeftAlone(string file)
        {
            // The Xbox save has no container for either. The device file is likely this PC's settings,
            // and the plus files likely the DLC campaign's saves, which wait until the main saves work.
            // Left uncovered, they are listed as left out before a transfer, and no container is offered
            // for them (#180).
            Assert.Equal(Outcome.NoTranslation, FinalFantasyVIIRemake().ToXbox(file).Outcome);
        }

        #endregion

        #region Hogwarts Legacy (#147, #152)

        private static readonly string[] HogwartsSaves = { "HL-00-00", "HL-00-10", "HL-00-11", "HL-00-12", "HL-00-13", "HL-00-14" };

        private static TranslationSimulator HogwartsLegacy()
        {
            // The Xbox table in the screenshots of #152. Every container holds one blob, "Data".
            var xboxFiles = new[] { "DisclaimerState" }.Concat(HogwartsSaves).Concat(new[] { "ModOperations", "SaveGameList", "UnplayedCharacters", "WelcomeState" })
                                                         .Select(container => new XboxFile(container, container, "Data")).ToArray();

            // The save files in the folder the reporter had copied to.
            var nonXboxFiles = HogwartsSaves.Select(save => save + ".sav").Concat(new[] { "SaveGameList.sav" }).ToArray();

            return new TranslationSimulator(Profile("HogwartsLegacy"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("HL-00-00")]
        [InlineData("HL-00-10")]
        [InlineData("HL-00-14")]
        [InlineData("SaveGameList")]
        public void HogwartsLegacy_FileOnBothSides_MapsBothWays(string name)
        {
            TranslationSimulator game = HogwartsLegacy();

            var toNonXbox = game.ToNonXbox(new XboxFile(name, name, "Data"));
            var toXbox = game.ToXbox(name + ".sav");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(name + ".sav", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(name + " | " + name + " | Data", toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("DisclaimerState")]
        [InlineData("ModOperations")]
        [InlineData("UnplayedCharacters")]
        [InlineData("WelcomeState")]
        public void HogwartsLegacy_ContainersNobodyReportedNeeding_AreLeftAlone(string container)
        {
            Assert.Equal(Outcome.NoTranslation, HogwartsLegacy().ToNonXbox(new XboxFile(container, container, "Data")).Outcome);
        }

        [Theory]
        [InlineData("HogwartsLegacy.exe")]
        [InlineData("Engine\\Binaries\\ThirdParty\\DbgHelp\\dbghelp.dll")]
        public void HogwartsLegacy_FilesOfTheGameItself_AreNotSentToXbox(string file)
        {
            // In one screenshot of #152 the folder picked was the one the game is installed in.
            Assert.Equal(Outcome.NoTranslation, HogwartsLegacy().ToXbox(file).Outcome);
        }

        [Fact]
        public void HogwartsLegacy_WithTheSaveRuleAlone_TheSaveListHasNoTranslation()
        {
            // What the reporter of #152 had set up, and why copying "SaveGameList" stopped with
            // "Relative file path translation to Xbox file ID not found".
            var saveRuleAlone = new[] { Translation("HL-00-${slot}", "HL-00-${slot}", "Data", "HL-00-${slot}.sav", "(?<slot>[0-9]{2})") };
            var game = new TranslationSimulator(saveRuleAlone, new[] { new XboxFile("SaveGameList", "SaveGameList", "Data") }, new string[0]);

            Assert.Equal(Outcome.NoTranslation, game.ToNonXbox(new XboxFile("SaveGameList", "SaveGameList", "Data")).Outcome);
        }

        [Fact]
        public void HogwartsLegacy_XboxSaveNotOnTheOtherSide_IsCreatedUnderTheSameName()
        {
            // Not in either thread: going by the names, a second character's saves would be "HL-01-...".
            var game = new TranslationSimulator(Profile("HogwartsLegacy"), new[] { new XboxFile("HL-01-00", "HL-01-00", "Data") }, new string[0]);

            var toNonXbox = game.ToNonXbox(new XboxFile("HL-01-00", "HL-01-00", "Data"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal("HL-01-00.sav", toNonXbox.RelativePath);
        }

        [Fact]
        public void HogwartsLegacy_SaveWithNoXboxContainer_NeedsOneOfItsOwnName()
        {
            Assert.Equal(Outcome.NoContainer, HogwartsLegacy().ToXbox("HL-00-01.sav").Outcome);

            string problem;
            string[] names = Profile("HogwartsLegacy").First().NewContainerNames("HL-00-01.sav", TranslationSimulator.XboxProfileID, out problem);
            Assert.Equal(new[] { "HL-00-01", "HL-00-01" }, names);
        }

        #endregion

        #region Hellblade: Senua's Sacrifice (#148)

        private const string HellbladeContainer = "UE4DefaultSaveGameContainer";

        private static TranslationSimulator Hellblade()
        {
            // No file table was posted. These are the names the profile in the issue spells out:
            // one container, with a blob for each of the two save files.
            var xboxFiles = new[] { "HellbladeExtSaveData", "HellbladeSave_0" }.Select(blob => new XboxFile(HellbladeContainer, HellbladeContainer, blob)).ToArray();
            var nonXboxFiles = new[] { "HellbladeExtSaveData.sav", "HellbladeSave_0.sav" };

            return new TranslationSimulator(Profile("HellbladeSenuasSacrifice"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("HellbladeExtSaveData")]
        [InlineData("HellbladeSave_0")]
        public void Hellblade_SaveFile_MapsBothWays(string name)
        {
            TranslationSimulator game = Hellblade();

            var toNonXbox = game.ToNonXbox(new XboxFile(HellbladeContainer, HellbladeContainer, name));
            var toXbox = game.ToXbox(name + ".sav");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(name + ".sav", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(HellbladeContainer + " | " + HellbladeContainer + " | " + name, toXbox.XboxFile.ToString());
        }

        [Fact]
        public void Hellblade_AnyOtherName_IsLeftAlone()
        {
            // The profile names its two files outright, so nothing else moves in either direction.
            Assert.Equal(Outcome.NoTranslation, Hellblade().ToXbox("HellbladeSave_1.sav").Outcome);
            Assert.Equal(Outcome.NoTranslation, Hellblade().ToNonXbox(new XboxFile(HellbladeContainer, HellbladeContainer, "HellbladeSave_1")).Outcome);
        }

        #endregion

        #region Gears 5 (#124)

        private const string GearsContainer = "UE4DefaultSaveGameContainer";

        private static TranslationSimulator Gears5()
        {
            // Both tables come from the saves attached to the issue. Every Xbox file is a blob in one container.
            var xboxFiles = new[] { "CampaignProfile", "CampaignToC", "GearGameSaveGame", "GearSaveSlot_0", "GearSaveSlot_5" }
                .Select(blob => new XboxFile(GearsContainer, "Gears5", blob)).ToArray();
            var nonXboxFiles = new[] { "CampaignToC", "GearGameSaveGame", "GearSaveSlot_0", "GearSaveSlot_5" };

            return new TranslationSimulator(Profile("Gears5"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("CampaignToC")]
        [InlineData("GearGameSaveGame")]
        [InlineData("GearSaveSlot_0")]
        [InlineData("GearSaveSlot_5")]
        public void Gears5_FileOnBothSides_MapsBothWays(string name)
        {
            TranslationSimulator game = Gears5();

            var toNonXbox = game.ToNonXbox(new XboxFile(GearsContainer, "Gears5", name));
            var toXbox = game.ToXbox(name);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(name, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(GearsContainer + " | Gears5 | " + name, toXbox.XboxFile.ToString());
        }

        [Fact]
        public void Gears5_XboxOnlyFile_IsCreatedUnderTheSameName()
        {
            var toNonXbox = Gears5().ToNonXbox(new XboxFile(GearsContainer, "Gears5", "CampaignProfile"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal("CampaignProfile", toNonXbox.RelativePath);
        }

        [Fact]
        public void Gears5_SteamCloudFile_IsNotSentToXbox()
        {
            // The rule posted in the thread took any name, dots included. Steam can leave this file in the folder.
            Assert.Equal(Outcome.NoTranslation, Gears5().ToXbox("steam_autocloud.vdf").Outcome);
        }

        #endregion

        #region Call of the Wild: The Angler (#92)

        private static readonly string[] AnglerRootFiles = { "online_cache", "player_save_data", "player_settings" };
        private static readonly string[] AnglerSlotFiles = { "metadata", "online_cache", "player_save_data", "player_settings" };

        private static TranslationSimulator TheAngler()
        {
            // The tables posted in the issue. Each of five slots is a container of its own, and the files
            // outside the slots are in one more.
            var xboxFiles = AnglerRootFiles.Select(blob => new XboxFile("CotWTheAngler", "player_save_data", blob))
                .Concat(Enumerable.Range(0, 5).SelectMany(slot => AnglerSlotFiles.Select(blob => new XboxFile("CotWTheAngler/slots/" + slot, "metadata", blob))))
                .ToArray();
            var nonXboxFiles = AnglerRootFiles
                .Concat(Enumerable.Range(0, 5).SelectMany(slot => AnglerSlotFiles.Select(file => "slots\\" + slot + "\\" + file)))
                .ToArray();

            return new TranslationSimulator(Profile("CallOfTheWildTheAngler"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("0", "metadata")]
        [InlineData("0", "player_save_data")]
        [InlineData("2", "online_cache")]
        [InlineData("4", "player_settings")]
        public void TheAngler_SlotFile_MapsBothWays(string slot, string file)
        {
            TranslationSimulator game = TheAngler();
            string container = "CotWTheAngler/slots/" + slot;
            string path = "slots\\" + slot + "\\" + file;

            var toNonXbox = game.ToNonXbox(new XboxFile(container, "metadata", file));
            var toXbox = game.ToXbox(path);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(container + " | metadata | " + file, toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("online_cache")]
        [InlineData("player_save_data")]
        [InlineData("player_settings")]
        public void TheAngler_FileOutsideTheSlots_MapsBothWays(string file)
        {
            TranslationSimulator game = TheAngler();

            var toNonXbox = game.ToNonXbox(new XboxFile("CotWTheAngler", "player_save_data", file));
            var toXbox = game.ToXbox(file);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(file, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("CotWTheAngler | player_save_data | " + file, toXbox.XboxFile.ToString());
        }

        [Fact]
        public void TheAngler_SlotWithNoXboxContainer_NeedsOneOfItsOwnName()
        {
            Assert.Equal(Outcome.NoContainer, TheAngler().ToXbox("slots\\5\\metadata").Outcome);

            string problem;
            string[] names = Profile("CallOfTheWildTheAngler").First().NewContainerNames("slots\\5\\metadata", TranslationSimulator.XboxProfileID, out problem);
            Assert.Equal(new[] { "CotWTheAngler/slots/5", "metadata" }, names);
        }

        #endregion

        #region The Alters (#135, #136)

        // No file table was posted. These names are made up to fit the patterns of the translation in
        // the thread, which two people there used.
        private static readonly string[] AltersSaves = { "playthrough_8F3A2C", "8F3A2C-ACT1-day-3-v-1", "8F3A2C-Journey2-day-14-v-0" };

        private static TranslationSimulator TheAlters()
        {
            var names = AltersSaves.Concat(new[] { "PlayerProfile" }).ToArray();
            return new TranslationSimulator(Profile("TheAlters"), names.Select(name => new XboxFile(name, name, "Data")).ToArray(), names.Select(name => name + ".sav").ToArray());
        }

        [Theory]
        [InlineData("playthrough_8F3A2C")]
        [InlineData("8F3A2C-ACT1-day-3-v-1")]
        [InlineData("8F3A2C-Journey2-day-14-v-0")]
        public void TheAlters_Save_MapsBothWays(string name)
        {
            TranslationSimulator game = TheAlters();

            var toNonXbox = game.ToNonXbox(new XboxFile(name, name, "Data"));
            var toXbox = game.ToXbox(name + ".sav");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(name + ".sav", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(name + " | " + name + " | Data", toXbox.XboxFile.ToString());
        }

        [Fact]
        public void TheAlters_PlayerProfile_IsLeftAlone()
        {
            // Copying it made the game crash for one of the people in #135, who found the two versions
            // write it differently.
            Assert.Equal(Outcome.NoTranslation, TheAlters().ToXbox("PlayerProfile.sav").Outcome);
            Assert.Equal(Outcome.NoTranslation, TheAlters().ToNonXbox(new XboxFile("PlayerProfile", "PlayerProfile", "Data")).Outcome);
        }

        #endregion

        #region DIRT 5 (#108)

        private static TranslationSimulator Dirt5()
        {
            // The Xbox table in the screenshot of #108: one container holding every file under its path.
            // Two names are cut off in the screenshot; the first ghost is spelled out in the error box.
            var xboxFiles = new[] { "ghosts/6_17663734281804447716.spooky", "ghosts/6_3812766141409", "profile/items.prf", "profile/private.prf",
                                    "profile/public.prf", "profile/settings.json", "recipies/10340993300678" }
                .Select(blob => new XboxFile("Dirt5", "SaveData", blob)).ToArray();
            var nonXboxFiles = new[] { "items.prf", "private.prf", "public.prf" };

            return new TranslationSimulator(Profile("Dirt5"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("items")]
        [InlineData("private")]
        [InlineData("public")]
        public void Dirt5_ProfileFile_MapsBothWays(string name)
        {
            // The three files the reporter matched by hand, after which the progress carried over.
            TranslationSimulator game = Dirt5();

            var toNonXbox = game.ToNonXbox(new XboxFile("Dirt5", "SaveData", "profile/" + name + ".prf"));
            var toXbox = game.ToXbox(name + ".prf");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(name + ".prf", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("Dirt5 | SaveData | profile/" + name + ".prf", toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("ghosts/6_17663734281804447716.spooky")]
        [InlineData("profile/settings.json")]
        [InlineData("recipies/10340993300678")]
        public void Dirt5_OtherXboxFiles_AreLeftAlone(string blob)
        {
            Assert.Equal(Outcome.NoTranslation, Dirt5().ToNonXbox(new XboxFile("Dirt5", "SaveData", blob)).Outcome);
        }

        #endregion

        #region Lords of the Fallen (#98)

        private static TranslationSimulator LordsOfTheFallen()
        {
            // The tables posted in the issue. On Xbox each save has two backups of its own, _b1 and _b2.
            var xboxFiles = new[] { "GeneralSave", "GeneralSave_b1", "GeneralSave_b2", "Save00", "Save00_b1", "Save00_b2" }
                .Select(container => new XboxFile(container, container, "Data")).ToArray();
            var nonXboxFiles = new[] { "GeneralSave.sav", "GeneralSaveBackup.sav", "Save00.sav", "Save02.sav", "SaveBackup.sav" };

            return new TranslationSimulator(Profile("LordsOfTheFallen"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("GeneralSave")]
        [InlineData("Save00")]
        public void LordsOfTheFallen_Save_MapsBothWays(string name)
        {
            TranslationSimulator game = LordsOfTheFallen();

            var toNonXbox = game.ToNonXbox(new XboxFile(name, name, "Data"));
            var toXbox = game.ToXbox(name + ".sav");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(name + ".sav", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(name + " | " + name + " | Data", toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("GeneralSave_b1")]
        [InlineData("Save00_b2")]
        public void LordsOfTheFallen_XboxBackups_AreLeftAlone(string container)
        {
            Assert.Equal(Outcome.NoTranslation, LordsOfTheFallen().ToNonXbox(new XboxFile(container, container, "Data")).Outcome);
        }

        [Theory]
        [InlineData("GeneralSaveBackup.sav")]
        [InlineData("SaveBackup.sav")]
        public void LordsOfTheFallen_SteamBackups_AreLeftAlone(string file)
        {
            Assert.Equal(Outcome.NoTranslation, LordsOfTheFallen().ToXbox(file).Outcome);
        }

        [Fact]
        public void LordsOfTheFallen_SteamOnlySave_NeedsAContainerOfItsOwnName()
        {
            Assert.Equal(Outcome.NoContainer, LordsOfTheFallen().ToXbox("Save02.sav").Outcome);

            string problem;
            string[] names = Profile("LordsOfTheFallen").Single().NewContainerNames("Save02.sav", TranslationSimulator.XboxProfileID, out problem);
            Assert.Equal(new[] { "Save02", "Save02" }, names);
        }

        #endregion

        #region Manor Lords (#87)

        private static readonly string[] ManorLordsSaves = { "autosave", "autosave_descr", "rtsSettings", "saveGame_1", "saveGame_1_descr" };

        private static TranslationSimulator ManorLords()
        {
            // The tables posted in the issue. The Steam side also has a picture and a coat of arms for
            // each save, which the Xbox side has nothing for.
            var xboxFiles = ManorLordsSaves.Select(container => new XboxFile(container, container, "Data")).ToArray();
            var nonXboxFiles = new[] { "autosave.png", "autosave.sav", "autosave_coat_0.png", "autosave_descr.sav", "rtsSettings.sav",
                                       "saveGame_1.png", "saveGame_1.sav", "saveGame_1_coat_0.png", "saveGame_1_descr.sav", "steam_autocloud.vdf" };

            return new TranslationSimulator(Profile("ManorLords"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("autosave")]
        [InlineData("autosave_descr")]
        [InlineData("rtsSettings")]
        [InlineData("saveGame_1")]
        [InlineData("saveGame_1_descr")]
        public void ManorLords_Save_MapsBothWays(string name)
        {
            TranslationSimulator game = ManorLords();

            var toNonXbox = game.ToNonXbox(new XboxFile(name, name, "Data"));
            var toXbox = game.ToXbox(name + ".sav");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(name + ".sav", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(name + " | " + name + " | Data", toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("autosave.png")]
        [InlineData("saveGame_1_coat_0.png")]
        [InlineData("steam_autocloud.vdf")]
        public void ManorLords_SteamOnlyFiles_AreNotSentToXbox(string file)
        {
            Assert.Equal(Outcome.NoTranslation, ManorLords().ToXbox(file).Outcome);
        }

        #endregion

        #region Eiyuden Chronicle: Rising (#17)

        private const string EiyudenContainer = "EiyudenSaveContainer";

        private static TranslationSimulator EiyudenChronicleRising()
        {
            // The tables in the screenshot posted in the issue. Every Xbox file is a blob in one container.
            var xboxFiles = new[] { "EcrSaveEc", "EcrSaveGame0", "EcrSaveGame1", "EcrSaveGame2", "EcrSaveInfo0", "EcrSaveInfo1", "EcrSaveInfo2", "EcrSaveSys" }
                .Select(blob => new XboxFile(EiyudenContainer, EiyudenContainer, blob)).ToArray();
            var nonXboxFiles = new[] { "EcrSaveGame0.sav", "EcrSaveInfo0.sav", "EcrSaveSys.sav", "steam_autocloud.vdf" };

            return new TranslationSimulator(Profile("EiyudenChronicleRising"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("EcrSaveGame0")]
        [InlineData("EcrSaveInfo0")]
        [InlineData("EcrSaveSys")]
        public void EiyudenChronicleRising_FileOnBothSides_MapsBothWays(string name)
        {
            TranslationSimulator game = EiyudenChronicleRising();

            var toNonXbox = game.ToNonXbox(new XboxFile(EiyudenContainer, EiyudenContainer, name));
            var toXbox = game.ToXbox(name + ".sav");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(name + ".sav", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(EiyudenContainer + " | " + EiyudenContainer + " | " + name, toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("EcrSaveEc")]
        [InlineData("EcrSaveGame2")]
        [InlineData("EcrSaveInfo2")]
        public void EiyudenChronicleRising_XboxOnlyFile_IsCreatedUnderItsName(string name)
        {
            var toNonXbox = EiyudenChronicleRising().ToNonXbox(new XboxFile(EiyudenContainer, EiyudenContainer, name));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(name + ".sav", toNonXbox.RelativePath);
        }

        [Fact]
        public void EiyudenChronicleRising_SteamCloudFile_IsNotSentToXbox()
        {
            Assert.Equal(Outcome.NoTranslation, EiyudenChronicleRising().ToXbox("steam_autocloud.vdf").Outcome);
        }

        #endregion

        #region Control (#82)

        private static TranslationSimulator Control()
        {
            // The tables in the screenshot posted in the issue in January 2026. The Steam list runs on
            // below the window; these are the rows it shows. The Steam version keeps each blob as a
            // file named after its container and itself. The Epic version keeps it as a .chunk file in
            // a folder named after the container, which is what the translations earlier in the thread are for.
            var xboxFiles = new[]
            {
                new XboxFile("achievements", "", "data"),
                new XboxFile("preferences", "", "data"),
                new XboxFile("savegame-slot-00", "", "global"),
                new XboxFile("savegame-slot-00", "", "hub"),
                new XboxFile("savegame-slot-00", "", "meta"),
                new XboxFile("savegame-slot-00", "", "persistent")
            };
            var nonXboxFiles = new[] { "preferences_data", "savegame-slot-00_containment", "savegame-slot-00_expedition", "savegame-slot-00_global",
                                       "savegame-slot-00_hub", "savegame-slot-00_maintenance", "savegame-slot-00_meta", "savegame-slot-00_persistent",
                                       "savegame-slot-00_research", "savegame-slot-01_global", "savegame-slot-01_hub" };

            return new TranslationSimulator(Profile("Control"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("preferences", "data")]
        [InlineData("savegame-slot-00", "global")]
        [InlineData("savegame-slot-00", "hub")]
        [InlineData("savegame-slot-00", "meta")]
        [InlineData("savegame-slot-00", "persistent")]
        public void Control_FileOnBothSides_MapsBothWays(string container, string blob)
        {
            TranslationSimulator game = Control();
            string file = container + "_" + blob;

            var toNonXbox = game.ToNonXbox(new XboxFile(container, "", blob));
            var toXbox = game.ToXbox(file);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(file, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(container + " |  | " + blob, toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("containment")]
        [InlineData("expedition")]
        [InlineData("maintenance")]
        [InlineData("research")]
        public void Control_SteamOnlyPartOfASlot_IsAddedToTheSlotsContainer(string blob)
        {
            var toXbox = Control().ToXbox("savegame-slot-00_" + blob);

            Assert.Equal(Outcome.NewFile, toXbox.Outcome);
            Assert.Equal("savegame-slot-00", toXbox.XboxFile.ContainerName1);
            Assert.Equal(blob, toXbox.NewFileID);
        }

        [Fact]
        public void Control_SteamOnlySlot_NeedsAContainerOfItsOwnName()
        {
            Assert.Equal(Outcome.NoContainer, Control().ToXbox("savegame-slot-01_global").Outcome);

            string problem;
            string[] names = Profile("Control").Single().NewContainerNames("savegame-slot-01_global", TranslationSimulator.XboxProfileID, out problem);
            Assert.Equal(new[] { "savegame-slot-01", "" }, names);
        }

        [Fact]
        public void Control_XboxAchievements_AreLeftAlone()
        {
            // The Steam folder has no such file. Steam keeps the achievements itself.
            Assert.Equal(Outcome.NoTranslation, Control().ToNonXbox(new XboxFile("achievements", "", "data")).Outcome);
        }

        [Fact]
        public void Control_EpicLayout_IsNotMatched()
        {
            Assert.Equal(Outcome.NoTranslation, Control().ToXbox("savegame-slot-00\\global.chunk").Outcome);
        }

        #endregion

        #region LEGO Star Wars: The Skywalker Saga (#52)

        private static TranslationSimulator SkywalkerSaga()
        {
            // This game is in the game library already. The issue is about the Steam version, which
            // writes its files' names in capitals where the Xbox save has small letters.
            StoredGameLibrary library = JsonSerializer.Deserialize<StoredGameLibrary>(GPSaveConverter.Properties.Resources.GameLibrary);
            IList<FileTranslation> translations = library.GameInfo.Single(g => g.PackageName == "WarnerBros.Interactive.LEGOStarWarsTheSkywalkerSag_ktmk1xygcecda").FileTranslations;

            // The tables in the screenshot posted in the issue. The Steam list stops before any slot
            // folder, so the slot file further down is written the same way as the ones shown.
            var xboxFiles = new[] { "achievements", "cutsceneprogress.blob", "dlcdata.blob", "profiledata.containerinfo", "settingsglobalprofile", "settingsplayer0profile" }
                .Select(blob => new XboxFile("profiledata", "profiledata", blob))
                .Concat(new[] { "achievementsystem.blob", "collectables.blob" }.Select(blob => new XboxFile("slot4", "slot4", blob)))
                .ToArray();
            var nonXboxFiles = new[] { "steam_autocloud.vdf", "PROFILEDATA\\ACHIEVEMENTS", "PROFILEDATA\\CUTSCENEPROGRESS.BLOB", "PROFILEDATA\\DLCDATA.BLOB",
                                       "PROFILEDATA\\PROFILEDATA.CONTAINERINFO", "PROFILEDATA\\SETTINGSGLOBALPROFILE", "PROFILEDATA\\SETTINGSPLAYER0PROFILE", "SLOT4\\COLLECTABLES.BLOB" };

            return new TranslationSimulator(translations, xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("profiledata", "achievements")]
        [InlineData("profiledata", "cutsceneprogress.blob")]
        [InlineData("profiledata", "profiledata.containerinfo")]
        [InlineData("slot4", "collectables.blob")]
        public void SkywalkerSaga_SteamNameInCapitals_MapsBothWays(string container, string blob)
        {
            TranslationSimulator game = SkywalkerSaga();
            string path = container.ToUpperInvariant() + "\\" + blob.ToUpperInvariant();

            var toXbox = game.ToXbox(path);
            var toNonXbox = game.ToNonXbox(new XboxFile(container, container, blob));

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(container + " | " + container + " | " + blob, toXbox.XboxFile.ToString());
            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.RelativePath);
        }

        #endregion

        #region Mount & Blade II: Bannerlord (#44)

        private static TranslationSimulator Bannerlord()
        {
            // The tables posted in the issue, with some of the save names. Each Xbox save is a blob whose
            // name ends in .00, in one container. The other two containers hold settings.
            var xboxFiles = new[] { new XboxFile("Cache", "", "stats.json.00"), new XboxFile("Configs", "", "BannerlordConfig.txt.00"), new XboxFile("Configs", "", "BannerlordGameKeys.xml.00") }
                .Concat(new[] { "Cisd", "Why 2 s", "save001", "saveauto1", "saveauto2", "saveauto3" }.Select(name => new XboxFile("GameSaves", "", name + ".sav.00")))
                .ToArray();
            var nonXboxFiles = new[] { "save001.sav", "saveauto1.sav", "saveauto2.sav", "saveauto3.sav", "steam_autocloud.vdf" };

            return new TranslationSimulator(Profile("MountAndBladeIIBannerlord"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("save001")]
        [InlineData("saveauto1")]
        [InlineData("saveauto3")]
        public void Bannerlord_SaveOnBothSides_MapsBothWays(string name)
        {
            TranslationSimulator game = Bannerlord();

            var toNonXbox = game.ToNonXbox(new XboxFile("GameSaves", "", name + ".sav.00"));
            var toXbox = game.ToXbox(name + ".sav");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(name + ".sav", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("GameSaves |  | " + name + ".sav.00", toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("Cisd")]
        [InlineData("Why 2 s")]
        public void Bannerlord_XboxOnlySave_IsCreatedWithoutThePartNumber(string name)
        {
            var toNonXbox = Bannerlord().ToNonXbox(new XboxFile("GameSaves", "", name + ".sav.00"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(name + ".sav", toNonXbox.RelativePath);
        }

        [Fact]
        public void Bannerlord_SteamOnlySave_IsAddedAsItsFirstPart()
        {
            // A name made up for the test. The Steam saves in the table all have an Xbox copy.
            var toXbox = Bannerlord().ToXbox("save002.sav");

            Assert.Equal(Outcome.NewFile, toXbox.Outcome);
            Assert.Equal("GameSaves", toXbox.XboxFile.ContainerName1);
            Assert.Equal("save002.sav.00", toXbox.NewFileID);
        }

        [Theory]
        [InlineData("Cache", "stats.json.00")]
        [InlineData("Configs", "BannerlordConfig.txt.00")]
        [InlineData("GameSaves", "save001.sav.01")]
        public void Bannerlord_SettingsAndFurtherParts_AreLeftAlone(string container, string blob)
        {
            // No second part of a save is in the table. If a save has one, it must not become a file of its own.
            Assert.Equal(Outcome.NoTranslation, Bannerlord().ToNonXbox(new XboxFile(container, "", blob)).Outcome);
        }

        [Fact]
        public void Bannerlord_SteamCloudFile_IsNotSentToXbox()
        {
            Assert.Equal(Outcome.NoTranslation, Bannerlord().ToXbox("steam_autocloud.vdf").Outcome);
        }

        #endregion

        #region Return to Monkey Island (#49)

        private static readonly string[] MonkeyIslandXboxFiles = { "Prefs.json", "Savegame1.png", "Savegame1.save", "save.bin" };

        private static TranslationSimulator ReturnToMonkeyIsland()
        {
            // The tables in the screenshot posted in the issue. The Steam list runs on below the window.
            var xboxFiles = MonkeyIslandXboxFiles.Select(blob => new XboxFile("UserProfile", "UserProfile", blob)).ToArray();
            var nonXboxFiles = new[] { "Hintlog.txt", "Log.txt", "Playlog.txt", "Prefs.json", "save.bin", "Savegame1.png", "Savegame1.save",
                                       "Savegame2.png", "Savegame2.save", "Savegame3.png", "Savegame3.save" };

            return new TranslationSimulator(Profile("ReturnToMonkeyIsland"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("Prefs.json")]
        [InlineData("Savegame1.png")]
        [InlineData("Savegame1.save")]
        [InlineData("save.bin")]
        public void ReturnToMonkeyIsland_FileOnBothSides_MapsBothWays(string name)
        {
            TranslationSimulator game = ReturnToMonkeyIsland();

            var toNonXbox = game.ToNonXbox(new XboxFile("UserProfile", "UserProfile", name));
            var toXbox = game.ToXbox(name);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(name, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("UserProfile | UserProfile | " + name, toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("Savegame2.save")]
        [InlineData("Savegame3.png")]
        public void ReturnToMonkeyIsland_SteamOnlySave_IsAddedToTheContainer(string name)
        {
            var toXbox = ReturnToMonkeyIsland().ToXbox(name);

            Assert.Equal(Outcome.NewFile, toXbox.Outcome);
            Assert.Equal("UserProfile", toXbox.XboxFile.ContainerName1);
            Assert.Equal(name, toXbox.NewFileID);
        }

        [Theory]
        [InlineData("Hintlog.txt")]
        [InlineData("Log.txt")]
        [InlineData("Playlog.txt")]
        public void ReturnToMonkeyIsland_Logs_AreNotSentToXbox(string name)
        {
            // The translation in the screenshot took any name, and would have put these in the Xbox save.
            Assert.Equal(Outcome.NoTranslation, ReturnToMonkeyIsland().ToXbox(name).Outcome);
        }

        #endregion

        #region Death Stranding (#61)

        private static TranslationSimulator DeathStranding()
        {
            // The tables posted in the issue. The Xbox save has 23 slots of each kind, but no quicksave15.
            // The paths on the other side are relative to the folder named with a long ID.
            var slots = new[] { "autosave", "manualsave", "quicksave" }
                .SelectMany(kind => Enumerable.Range(0, 23).Select(number => kind + number))
                .Where(slot => slot != "quicksave15");
            var xboxFiles = slots.Select(slot => new XboxFile(slot, "", "checkpoint.dat"))
                .Concat(new[] { "bindings.cfg", "game_settings.cfg", "profile.dat" }.Select(file => new XboxFile("profile", "", file)))
                .Concat(new[] { new XboxFile("transfer", "", "transfer.dat") })
                .ToArray();
            var nonXboxFiles = new[] { "manualsave0\\checkpoint.dat", "profile\\bindings.cfg", "profile\\game_settings.cfg", "profile\\profile.dat", "quicksave0\\checkpoint.dat" };

            return new TranslationSimulator(Profile("DeathStranding"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("manualsave0", "checkpoint.dat")]
        [InlineData("quicksave0", "checkpoint.dat")]
        [InlineData("profile", "bindings.cfg")]
        [InlineData("profile", "game_settings.cfg")]
        [InlineData("profile", "profile.dat")]
        public void DeathStranding_FileOnBothSides_MapsBothWays(string container, string blob)
        {
            TranslationSimulator game = DeathStranding();
            string path = container + "\\" + blob;

            var toNonXbox = game.ToNonXbox(new XboxFile(container, "", blob));
            var toXbox = game.ToXbox(path);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(container + " |  | " + blob, toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("autosave3")]
        [InlineData("manualsave22")]
        public void DeathStranding_XboxOnlySlot_IsCreatedInAFolderOfItsName(string slot)
        {
            var toNonXbox = DeathStranding().ToNonXbox(new XboxFile(slot, "", "checkpoint.dat"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(slot + "\\checkpoint.dat", toNonXbox.RelativePath);
        }

        [Fact]
        public void DeathStranding_SlotWithNoXboxContainer_NeedsOneOfItsOwnName()
        {
            Assert.Equal(Outcome.NoContainer, DeathStranding().ToXbox("quicksave15\\checkpoint.dat").Outcome);

            string problem;
            string[] names = Profile("DeathStranding").First().NewContainerNames("quicksave15\\checkpoint.dat", TranslationSimulator.XboxProfileID, out problem);
            Assert.Equal(new[] { "quicksave15", "" }, names);
        }

        [Fact]
        public void DeathStranding_XboxTransferFile_IsLeftAlone()
        {
            Assert.Equal(Outcome.NoTranslation, DeathStranding().ToNonXbox(new XboxFile("transfer", "", "transfer.dat")).Outcome);
        }

        #endregion

        #region Persona 4 Golden (#37)

        private static TranslationSimulator Persona4Golden()
        {
            // The tables posted in the issue. Each file is a container of its own name, holding one blob, "progress".
            var xboxFiles = new[] { "P4G.ini", "data0001.bin", "data0001.binslot", "system.bin", "system.binslot" }
                .Select(container => new XboxFile(container, "", "progress")).ToArray();
            var nonXboxFiles = new[] { "data0001.bin", "data0001.binslot", "data0002.bin", "data0002.binslot", "system.bin", "system.binslot" };

            return new TranslationSimulator(Profile("Persona4Golden"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("data0001.bin")]
        [InlineData("data0001.binslot")]
        public void Persona4Golden_SaveOnBothSides_MapsBothWays(string name)
        {
            // The two translations a user in the thread reported working.
            TranslationSimulator game = Persona4Golden();

            var toNonXbox = game.ToNonXbox(new XboxFile(name, "", "progress"));
            var toXbox = game.ToXbox(name);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(name, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(name + " |  | progress", toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("data0002.bin")]
        [InlineData("data0002.binslot")]
        public void Persona4Golden_SteamOnlySave_NeedsAContainerOfItsOwnName(string name)
        {
            Assert.Equal(Outcome.NoContainer, Persona4Golden().ToXbox(name).Outcome);

            string problem;
            FileTranslation translation = Profile("Persona4Golden").First(t => System.Text.RegularExpressions.Regex.IsMatch(name, t.NonXboxFilenameRegex));
            Assert.Equal(new[] { name, "" }, translation.NewContainerNames(name, TranslationSimulator.XboxProfileID, out problem));
        }

        [Theory]
        [InlineData("P4G.ini")]
        [InlineData("system.bin")]
        [InlineData("system.binslot")]
        public void Persona4Golden_FilesTheTranslationsLeaveOut_AreLeftAlone(string container)
        {
            // Not part of what was reported working, so not copied.
            Assert.Equal(Outcome.NoTranslation, Persona4Golden().ToNonXbox(new XboxFile(container, "", "progress")).Outcome);
        }

        #endregion

        #region TCG Card Shop Simulator (#254)

        private static TranslationSimulator TCGCardShopSimulator()
        {
            // The tables posted in the issue. Each Xbox slot is a container GameData_N, named twice, holding
            // one blob, PlayerData. The Steam folder has savedGames_Release0.gd and savedGames_Release1.gd,
            // with logs, settings and Unity analytics beside them.
            var xboxFiles = new[] { "GameData_0", "GameData_1", "GameData_2", "PlayerPrefs", "Settings" }
                .Select(container => new XboxFile(container, container, "PlayerData")).ToArray();
            var nonXboxFiles = new[]
            {
                "Player-prev.log",
                "Player.log",
                "SavedData.json",
                "savedGames_KeybindSetting.gd",
                "savedGames_Release0.gd",
                "savedGames_Release0.json",
                "savedGames_Release1.gd",
                "savedGames_ReleaseBackupFile0.json",
                "steam_autocloud.vdf",
                "Unity\\73bc2d01-2024-47ff-8ef6-312e0a9ff94a\\Analytics\\config",
                "Unity\\73bc2d01-2024-47ff-8ef6-312e0a9ff94a\\Analytics\\values",
                "Unity\\ShaderVariantAnalytics\\ShaderRuntimeInfoEvent.json"
            };

            return new TranslationSimulator(Profile("TCGCardShopSimulator"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("0")]
        [InlineData("1")]
        public void TCGCardShopSimulator_SlotOnBothSides_MapsBothWays(string slot)
        {
            TranslationSimulator game = TCGCardShopSimulator();
            string container = "GameData_" + slot;
            string path = "savedGames_Release" + slot + ".gd";

            var toNonXbox = game.ToNonXbox(new XboxFile(container, container, "PlayerData"));
            var toXbox = game.ToXbox(path);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(container + " | " + container + " | PlayerData", toXbox.XboxFile.ToString());
        }

        [Fact]
        public void TCGCardShopSimulator_XboxOnlySlot_IsCreatedOnSteam()
        {
            var toNonXbox = TCGCardShopSimulator().ToNonXbox(new XboxFile("GameData_2", "GameData_2", "PlayerData"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal("savedGames_Release2.gd", toNonXbox.RelativePath);
        }

        [Theory]
        [InlineData("PlayerPrefs")]
        [InlineData("Settings")]
        public void TCGCardShopSimulator_XboxSettings_AreLeftAlone(string container)
        {
            Assert.Equal(Outcome.NoTranslation, TCGCardShopSimulator().ToNonXbox(new XboxFile(container, container, "PlayerData")).Outcome);
        }

        [Theory]
        [InlineData("savedGames_Release0.json")]
        [InlineData("savedGames_ReleaseBackupFile0.json")]
        [InlineData("savedGames_KeybindSetting.gd")]
        [InlineData("SavedData.json")]
        [InlineData("Player.log")]
        public void TCGCardShopSimulator_OtherSteamFiles_AreLeftAlone(string path)
        {
            Assert.Equal(Outcome.NoTranslation, TCGCardShopSimulator().ToXbox(path).Outcome);
        }

        #endregion

        #region Resident Evil Village (#262) and Resident Evil 2 (#263)

        // Each Game Pass container, SaveDataNNN, holds three or four blobs with numbers for names, and
        // the Steam version keeps one dataNNN.bin for it. Blobs 1230789541 and 2246640833 are in every
        // container of both games. Which blob is the save is not known, so the translation takes
        // 1230789541 alone, to be tried; 2246640833 is the next candidate. Each container must give
        // exactly one blob, or several would be written onto the same Steam file.

        private static XboxFile[] Containers(params string[] rows)
        {
            // "SaveData000: 1230789541 2084659331" is a container and its blobs.
            return rows.SelectMany(row =>
            {
                string[] parts = row.Split(':');
                return parts[1].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(blob => new XboxFile(parts[0], "", blob));
            }).ToArray();
        }

        private static TranslationSimulator ResidentEvilVillage()
        {
            // The tables posted in #262.
            var xboxFiles = Containers(
                "SaveData00-1: 1230789541 2246640833 3789133773 926117261",
                "SaveData000: 1230789541 2084659331 2246640833",
                "SaveData001Slot: 1230789541 2084659331 2246640833",
                "SaveData002Slot: 1230789541 2084659331 2246640833",
                "SaveData003Slot: 1230789541 2084659331 2246640833",
                "SaveData004Slot: 1230789541 2084659331 2246640833",
                "SaveData030Slot: 1230789541 2084659331 2246640833",
                "SaveData040Slot: 1230789541 2246640833 3789133773",
                "SaveData041Slot: 1230789541 2084659331 2246640833",
                "SaveData042Slot: 1230789541 2084659331 2246640833",
                "SaveData043Slot: 1230789541 2084659331 2246640833",
                "SaveData044Slot: 1230789541 2084659331 2246640833");
            var nonXboxFiles = new[] { "data00-1.bin", "data030Slot.bin" };

            return new TranslationSimulator(Profile("ResidentEvilVillage"), xboxFiles, nonXboxFiles);
        }

        private static TranslationSimulator ResidentEvil2()
        {
            // The tables posted in #263.
            var xboxFiles = Containers(
                "SaveData00-1: 1230789541 2246640833 3789133773",
                "SaveData000: 1230789541 1779442705 2084659331 2246640833",
                "SaveData001Slot: 1230789541 1779442705 2084659331 2246640833",
                "SaveData021Slot: 1230789541 2246640833 4251998130");
            var nonXboxFiles = new[] { "data00-1.bin", "data000.bin", "data021Slot.bin" };

            return new TranslationSimulator(Profile("ResidentEvil2"), xboxFiles, nonXboxFiles);
        }

        private static TranslationSimulator ResidentEvil(string game)
        {
            return game == "ResidentEvilVillage" ? ResidentEvilVillage() : ResidentEvil2();
        }

        [Theory]
        [InlineData("ResidentEvilVillage", "00-1")]
        [InlineData("ResidentEvilVillage", "030Slot")]
        [InlineData("ResidentEvil2", "00-1")]
        [InlineData("ResidentEvil2", "000")]
        [InlineData("ResidentEvil2", "021Slot")]
        public void ResidentEvil_SaveOnBothSides_MapsBothWays(string game, string save)
        {
            TranslationSimulator simulator = ResidentEvil(game);
            string container = "SaveData" + save;
            string path = "data" + save + ".bin";

            var toNonXbox = simulator.ToNonXbox(new XboxFile(container, "", "1230789541"));
            var toXbox = simulator.ToXbox(path);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(container + " |  | 1230789541", toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("ResidentEvilVillage", "000")]
        [InlineData("ResidentEvilVillage", "001Slot")]
        [InlineData("ResidentEvilVillage", "044Slot")]
        [InlineData("ResidentEvil2", "001Slot")]
        public void ResidentEvil_XboxOnlySave_IsCreatedOnSteam(string game, string save)
        {
            var toNonXbox = ResidentEvil(game).ToNonXbox(new XboxFile("SaveData" + save, "", "1230789541"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal("data" + save + ".bin", toNonXbox.RelativePath);
        }

        [Theory]
        [InlineData("ResidentEvilVillage")]
        [InlineData("ResidentEvil2")]
        public void ResidentEvil_EachContainer_GivesOneBlobOnly(string game)
        {
            TranslationSimulator simulator = ResidentEvil(game);
            XboxFile[] xboxFiles = game == "ResidentEvilVillage"
                ? Containers("SaveData00-1: 1230789541 2246640833 3789133773 926117261", "SaveData000: 1230789541 2084659331 2246640833", "SaveData040Slot: 1230789541 2246640833 3789133773")
                : Containers("SaveData000: 1230789541 1779442705 2084659331 2246640833", "SaveData021Slot: 1230789541 2246640833 4251998130");

            foreach (var container in xboxFiles.GroupBy(f => f.ContainerName1))
            {
                var taken = container.Where(f => simulator.ToNonXbox(f).Outcome != Outcome.NoTranslation).Select(f => f.FileID).ToList();
                Assert.Equal(new[] { "1230789541" }, taken);
            }
        }

        #endregion

        #region Resident Evil 7 (#270)

        // The same layout as Resident Evil 2 and Village above, except that each container's second
        // name repeats its first. The posted Game Pass save has one container, and the Steam folder
        // holds four .bin files and a .json file of the game's own. Blob 1230789541 was tried first,
        // as for the other two games, and the game did not list the copied save (#270, 2026-12-27).
        // 2246640833 was tried next, with the same result. 85019829, the last candidate, is tried now.
        // The tables posted in #437 have a
        // SaveData00-3 container beside SaveData00-1, so the group takes any 00-N.

        private static TranslationSimulator ResidentEvil7()
        {
            // The tables posted in #270.
            var xboxFiles = new[] { "1230789541", "2246640833", "85019829" }
                .Select(blob => new XboxFile("SaveData001Slot", "SaveData001Slot", blob)).ToArray();
            var nonXboxFiles = new[] { "data00-1.bin", "data00-3.bin", "data000.bin", "data001Slot.bin", "RESIDENT EVIL 7 biohazard.json" };

            return new TranslationSimulator(Profile("ResidentEvil7"), xboxFiles, nonXboxFiles);
        }

        [Fact]
        public void ResidentEvil7_SaveOnBothSides_MapsBothWays()
        {
            TranslationSimulator game = ResidentEvil7();

            var toNonXbox = game.ToNonXbox(new XboxFile("SaveData001Slot", "SaveData001Slot", "85019829"));
            var toXbox = game.ToXbox("data001Slot.bin");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("data001Slot.bin", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("SaveData001Slot | SaveData001Slot | 85019829", toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("1230789541")]
        [InlineData("2246640833")]
        public void ResidentEvil7_OtherBlobs_AreLeftAlone(string blob)
        {
            Assert.Equal(Outcome.NoTranslation, ResidentEvil7().ToNonXbox(new XboxFile("SaveData001Slot", "SaveData001Slot", blob)).Outcome);
        }

        [Theory]
        [InlineData("data00-1.bin")]
        [InlineData("data00-3.bin")]
        [InlineData("data000.bin")]
        public void ResidentEvil7_SteamOnlySave_HasNoContainer(string path)
        {
            Assert.Equal(Outcome.NoContainer, ResidentEvil7().ToXbox(path).Outcome);
        }

        [Theory]
        [InlineData("RESIDENT EVIL 7 biohazard.json")]
        public void ResidentEvil7_OtherSteamFiles_AreLeftAlone(string path)
        {
            Assert.Equal(Outcome.NoTranslation, ResidentEvil7().ToXbox(path).Outcome);
        }

        private static TranslationSimulator ResidentEvil7FourContainers()
        {
            // The tables posted in #437: four containers, each with the same three blobs, and a Steam file for each.
            var containers = new[] { "SaveData00-1", "SaveData00-3", "SaveData000", "SaveData001Slot" };
            var xboxFiles = containers
                .SelectMany(container => new[] { "1230789541", "2246640833", "85019829" }.Select(blob => new XboxFile(container, container, blob)))
                .ToArray();
            var nonXboxFiles = new[] { "data00-1.bin", "data00-3.bin", "data000.bin", "data001Slot.bin" };

            return new TranslationSimulator(Profile("ResidentEvil7"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("00-1")]
        [InlineData("00-3")]
        [InlineData("000")]
        [InlineData("001Slot")]
        public void ResidentEvil7_FourContainers_EachMapsBothWays(string save)
        {
            TranslationSimulator game = ResidentEvil7FourContainers();
            string container = "SaveData" + save;

            var toNonXbox = game.ToNonXbox(new XboxFile(container, container, "85019829"));
            var toXbox = game.ToXbox("data" + save + ".bin");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("data" + save + ".bin", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(container + " | " + container + " | 85019829", toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("SaveData00-3", "1230789541")]
        [InlineData("SaveData00-3", "2246640833")]
        [InlineData("SaveData000", "2246640833")]
        public void ResidentEvil7_FourContainers_OtherBlobsAreLeftAlone(string container, string blob)
        {
            Assert.Equal(Outcome.NoTranslation, ResidentEvil7FourContainers().ToNonXbox(new XboxFile(container, container, blob)).Outcome);
        }

        #endregion

        #region ONE PIECE PIRATE WARRIORS 4 (#267)

        private static TranslationSimulator OnePiecePirateWarriors4()
        {
            // The tables posted in the issue. Each Game Pass container holds one blob, WholeData, and has a
            // second name of numbers that differs between containers, so the translation matches any second
            // name. The Steam folder has one file for the save slot and one for the user's data.
            var xboxFiles = new[]
            {
                new XboxFile("SlotData0", "0000009 000 39 005 000 012", "WholeData"),
                new XboxFile("SystemData", "0000000 000 39 005 000 012", "WholeData")
            };
            var nonXboxFiles = new[] { "OP4WINSLOT0000.dat", "OP4WINUSER.dat", "steam_autocloud.vdf" };

            return new TranslationSimulator(Profile("OnePiecePirateWarriors4"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("OP4WINSLOT0000.dat", "SlotData0 | 0000009 000 39 005 000 012 | WholeData")]
        [InlineData("OP4WINUSER.dat", "SystemData | 0000000 000 39 005 000 012 | WholeData")]
        public void OnePiecePirateWarriors4_FileOnBothSides_MapsBothWays(string path, string xboxFile)
        {
            TranslationSimulator game = OnePiecePirateWarriors4();
            string[] names = xboxFile.Split(new[] { " | " }, System.StringSplitOptions.None);

            var toNonXbox = game.ToNonXbox(new XboxFile(names[0], names[1], names[2]));
            var toXbox = game.ToXbox(path);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(xboxFile, toXbox.XboxFile.ToString());
        }

        [Fact]
        public void OnePiecePirateWarriors4_SteamOnlySlot_HasNoContainerToName()
        {
            // The second name of a new container is not known, so a slot the Xbox save lacks cannot be made.
            Assert.Equal(Outcome.NoContainer, OnePiecePirateWarriors4().ToXbox("OP4WINSLOT0001.dat").Outcome);
        }

        [Fact]
        public void OnePiecePirateWarriors4_SteamCloudFile_IsLeftAlone()
        {
            Assert.Equal(Outcome.NoTranslation, OnePiecePirateWarriors4().ToXbox("steam_autocloud.vdf").Outcome);
        }

        #endregion

        #region Call of Duty (#272)

        private static TranslationSimulator CallOfDuty()
        {
            // The Xbox table posted in the issue. Call of Duty is several games in one package: the
            // progression saves sit in a container per title folder (7300, 7301, 7500, 7501), beside
            // settings, keybinds and profile files for each cod23 to cod26.
            var containers = new[]
            {
                "7300/cerberus_savegame_progression_1", "7300/cerberus_savegame_progression_2", "7300/cerberus_savegame_progression_3", "7300/cerberus_savegame_shared_progression",
                "7301/cerberus_savegame_progression_1", "7301/cerberus_savegame_progression_2", "7301/cerberus_savegame_progression_3", "7301/cerberus_savegame_shared_progression",
                "7500/rex_savegame_progression_1", "7500/rex_savegame_progression_2", "7500/rex_savegame_progression_3",
                "7501/rex_savegame_progression_1", "7501/rex_savegame_progression_2", "7501/rex_savegame_progression_3", "7501/rex_savegame_shared_progression",
                "favoritesettings.cod25.pc.2.cdb", "favoritesettings.pc.2.cdb", "g.p.1.0.b0", "g.p.cod26.1.0.b", "gamerprofile.pc.0.csm",
                "keybinds.pc.cod26.kb", "settingspresets.pc.cdb", "sp24/savegame_1.svg", "sp26/savegame_1.svg"
            };
            var xboxFiles = containers.Select(container => new XboxFile(container, "", "save")).ToArray();

            // The reporter listed the files of the 7501 folder. The translation's save folder is the
            // SteamCloud folder above it, so the same files are written here with their title folder.
            var nonXboxFiles = new[]
            {
                "7501\\rex_savegame_progression_1.csf",
                "7501\\rex_savegame_progression_2.csf",
                "7501\\rex_savegame_progression_3.csf",
                "7501\\rex_savegame_shared_progression.csf"
            };

            return new TranslationSimulator(Profile("CallOfDuty"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("rex_savegame_progression_1")]
        [InlineData("rex_savegame_progression_3")]
        [InlineData("rex_savegame_shared_progression")]
        public void CallOfDuty_SaveOnBothSides_MapsBothWays(string name)
        {
            TranslationSimulator game = CallOfDuty();
            string path = "7501\\" + name + ".csf";

            var toXbox = game.ToXbox(path);
            var toNonXbox = game.ToNonXbox(new XboxFile("7501/" + name, "", "save"));

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("7501/" + name + " |  | save", toXbox.XboxFile.ToString());
            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.RelativePath);
        }

        [Fact]
        public void CallOfDuty_AnotherTitlesSave_GoesToItsOwnFolder()
        {
            var toNonXbox = CallOfDuty().ToNonXbox(new XboxFile("7300/cerberus_savegame_progression_1", "", "save"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal("7300\\cerberus_savegame_progression_1.csf", toNonXbox.RelativePath);
        }

        [Fact]
        public void CallOfDuty_SteamSaveWithNoXboxContainer_CanHaveOneMade()
        {
            // 7500 has no shared_progression container on Xbox. The names spell out one container, so
            // a transfer can offer to create it.
            Assert.Equal(Outcome.NoContainer, CallOfDuty().ToXbox("7500\\rex_savegame_shared_progression.csf").Outcome);

            string problem;
            string[] names = Profile("CallOfDuty").Single().NewContainerNames("7500\\rex_savegame_shared_progression.csf", TranslationSimulator.XboxProfileID, out problem);
            Assert.Equal(new[] { "7500/rex_savegame_shared_progression", "" }, names);
        }

        [Theory]
        [InlineData("favoritesettings.pc.2.cdb")]
        [InlineData("g.p.1.0.b0")]
        [InlineData("gamerprofile.pc.0.csm")]
        [InlineData("keybinds.pc.cod26.kb")]
        [InlineData("sp24/savegame_1.svg")]
        public void CallOfDuty_SettingsAndProfileFiles_AreLeftAlone(string container)
        {
            Assert.Equal(Outcome.NoTranslation, CallOfDuty().ToNonXbox(new XboxFile(container, "", "save")).Outcome);
        }

        [Fact]
        public void CallOfDuty_FileOutsideATitleFolder_IsLeftAlone()
        {
            // What the reporter's own location, the 7501 folder itself, lists. The tool has to be pointed
            // at the SteamCloud folder for the translation to see the title folder.
            Assert.Equal(Outcome.NoTranslation, CallOfDuty().ToXbox("rex_savegame_progression_1.csf").Outcome);
        }

        #endregion

        #region DEATH STRANDING DIRECTOR'S CUT (#274)

        private static TranslationSimulator DeathStrandingDirectorsCut()
        {
            // The tables posted in the issue. The Xbox save has 23 slots of each kind; the other side has
            // two of them and the profile folder, relative to the folder named with a long ID.
            var slots = new[] { "autosave", "manualsave", "quicksave" }
                .SelectMany(kind => Enumerable.Range(0, 23).Select(number => kind + number));
            var xboxFiles = slots.Select(slot => new XboxFile(slot, "", "checkpoint.dat"))
                .Concat(new[] { "bindings.cfg", "game_settings.cfg", "profile.dat" }.Select(file => new XboxFile("profile", "", file)))
                .ToArray();
            var nonXboxFiles = new[] { "manualsave0\\checkpoint.dat", "profile\\bindings.cfg", "profile\\game_settings.cfg", "profile\\profile.dat", "quicksave0\\checkpoint.dat" };

            return new TranslationSimulator(Profile("DeathStrandingDirectorsCut"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("manualsave0", "checkpoint.dat")]
        [InlineData("quicksave0", "checkpoint.dat")]
        [InlineData("profile", "profile.dat")]
        public void DeathStrandingDirectorsCut_FileOnBothSides_MapsBothWays(string container, string blob)
        {
            TranslationSimulator game = DeathStrandingDirectorsCut();
            string path = container + "\\" + blob;

            var toNonXbox = game.ToNonXbox(new XboxFile(container, "", blob));
            var toXbox = game.ToXbox(path);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(container + " |  | " + blob, toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("autosave0")]
        [InlineData("autosave22")]
        [InlineData("manualsave10")]
        [InlineData("quicksave15")]
        public void DeathStrandingDirectorsCut_XboxOnlySlot_IsCreatedInAFolderOfItsName(string slot)
        {
            var toNonXbox = DeathStrandingDirectorsCut().ToNonXbox(new XboxFile(slot, "", "checkpoint.dat"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(slot + "\\checkpoint.dat", toNonXbox.RelativePath);
        }

        [Theory]
        [InlineData("bindings.cfg")]
        [InlineData("game_settings.cfg")]
        public void DeathStrandingDirectorsCut_Settings_AreLeftAlone(string file)
        {
            TranslationSimulator game = DeathStrandingDirectorsCut();

            Assert.Equal(Outcome.NoTranslation, game.ToNonXbox(new XboxFile("profile", "", file)).Outcome);
            Assert.Equal(Outcome.NoTranslation, game.ToXbox("profile\\" + file).Outcome);
        }

        [Fact]
        public void DeathStrandingDirectorsCut_DotInTheBlobName_IsNotAWildcard()
        {
            Assert.Equal(Outcome.NoTranslation, DeathStrandingDirectorsCut().ToNonXbox(new XboxFile("manualsave0", "", "checkpointXdat")).Outcome);
        }

        #endregion

        #region PlateUp! (#277, #351)

        private static readonly string[] PlateUpXboxBlobs =
        {
            "Full\\1\\1792900306.plateupsave", "Full\\1\\1792900383.plateupsave", "Full\\1\\1792900517.plateupsave", "Full\\1\\1792900523.plateupsave",
            "Profile\\1792900264.plateupsave", "Profile\\1792900269.plateupsave",
            "Progress\\1792900278.plateupsave", "Progress\\1792900306.plateupsave", "Progress\\1792900525.plateupsave"
        };

        private static TranslationSimulator PlateUp(params string[] extraSteamFiles)
        {
            // The tables posted in #277. The game now keeps each save file as a blob named with its path
            // on Steam, in one container. In 2024 (#81) it kept the whole save in one blob instead.
            var xboxFiles = PlateUpXboxBlobs.Select(blob => new XboxFile("SaveContainer", "Game Save", blob)).ToArray();
            var nonXboxFiles = new[]
            {
                "Player-prev.log", "Player.log", "steam_autocloud.vdf",
                "Full\\1\\1792897689.plateupsave", "Full\\1\\1792897893.plateupsave", "Full\\1\\1792897944.plateupsave", "Full\\1\\1792898154.plateupsave", "Full\\1\\1792898330.plateupsave",
                "Profile\\1792895209.plateupsave", "Profile\\1792895210.plateupsave", "Profile\\1792895340.plateupsave", "Profile\\1792895341.plateupsave", "Profile\\1792895343.plateupsave",
                "Progress\\1792722924.plateupsave", "Progress\\1792894752.plateupsave", "Progress\\1792895116.plateupsave", "Progress\\1792895369.plateupsave", "Progress\\1792898333.plateupsave"
            }.Concat(extraSteamFiles).ToArray();

            return new TranslationSimulator(Profile("PlateUp"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("Full\\1\\1792898154.plateupsave")]
        [InlineData("Profile\\1792895343.plateupsave")]
        [InlineData("Progress\\1792898333.plateupsave")]
        public void PlateUp_SteamFile_IsAddedToTheXboxContainerUnderItsPath(string path)
        {
            var toXbox = PlateUp().ToXbox(path);

            Assert.Equal(Outcome.NewFile, toXbox.Outcome);
            Assert.Equal("SaveContainer | Game Save", toXbox.XboxFile.ContainerName1 + " | " + toXbox.XboxFile.ContainerName2);
            Assert.Equal(path, toXbox.NewFileID);
        }

        [Theory]
        [InlineData("Full\\1\\1792900306.plateupsave")]
        [InlineData("Progress\\1792900525.plateupsave")]
        public void PlateUp_XboxFile_GoesToTheSamePathOnSteam(string blob)
        {
            var toNonXbox = PlateUp().ToNonXbox(new XboxFile("SaveContainer", "Game Save", blob));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(blob, toNonXbox.RelativePath);
        }

        [Fact]
        public void PlateUp_FileOnBothSides_MapsBothWays()
        {
            // The posted tables share no file, so this one is put on the Steam side as well.
            const string path = "Profile\\1792900264.plateupsave";
            TranslationSimulator game = PlateUp(path);

            var toXbox = game.ToXbox(path);
            var toNonXbox = game.ToNonXbox(new XboxFile("SaveContainer", "Game Save", path));

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("SaveContainer | Game Save | " + path, toXbox.XboxFile.ToString());
            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.RelativePath);
        }

        [Theory]
        [InlineData("Player.log")]
        [InlineData("steam_autocloud.vdf")]
        public void PlateUp_LogsAndSteamFiles_AreLeftAlone(string path)
        {
            Assert.Equal(Outcome.NoTranslation, PlateUp().ToXbox(path).Outcome);
        }

        private static TranslationSimulator PlateUpSecondReport()
        {
            // The tables posted in #351, copying from Game Pass to Steam. Besides what #277 showed, the
            // Xbox container holds saves under Full\3 and Full\4, a Preferences folder, the old single-file
            // SaveBlob (#81) and fsim_status.txt. The Steam folder has no Full or Preferences folder.
            string[] blobs =
            {
                "Full\\1\\1722643027.plateupsave", "Full\\1\\1722643044.plateupsave", "Full\\3\\1710018085.plateupsave", "Full\\3\\1710018330.plateupsave",
                "Full\\4\\1710092329.plateupsave", "Full\\4\\1710092499.plateupsave", "Preferences\\1767922721.plateupsave", "Preferences\\1767922722.plateupsave",
                "Profile\\1722398043.plateupsave", "Profile\\1722398045.plateupsave", "Profile\\1767922695.plateupsave", "Profile\\1767922696.plateupsave",
                "Progress\\1734493596.plateupsave", "Progress\\1734493845.plateupsave", "Progress\\1767922708.plateupsave", "Progress\\1794722092.plateupsave",
                "Progress\\1794722309.plateupsave", "SaveBlob", "fsim_status.txt"
            };
            var xboxFiles = blobs.Select(blob => new XboxFile("SaveContainer", "Game Save", blob)).ToArray();
            var nonXboxFiles = new[]
            {
                "Player-prev.log", "Player.log", "steam_autocloud.vdf", "Profile\\1767836625.plateupsave",
                "Profile\\1767836629.plateupsave", "Profile\\1767836633.plateupsave", "Profile\\1767836638.plateupsave", "Profile\\1767836640.plateupsave",
                "Progress\\1767836359.plateupsave", "Progress\\1767836448.plateupsave", "Progress\\1767836700.plateupsave", "Progress\\1767838852.plateupsave",
                "Progress\\1767925196.plateupsave"
            };

            return new TranslationSimulator(Profile("PlateUp"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("Full\\3\\1710018330.plateupsave")]
        [InlineData("Full\\4\\1710092499.plateupsave")]
        [InlineData("Profile\\1767922696.plateupsave")]
        [InlineData("Progress\\1794722309.plateupsave")]
        public void PlateUp_SecondReport_XboxFile_GoesToTheSamePathOnSteam(string blob)
        {
            var toNonXbox = PlateUpSecondReport().ToNonXbox(new XboxFile("SaveContainer", "Game Save", blob));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(blob, toNonXbox.RelativePath);
        }

        [Theory]
        [InlineData("Preferences\\1767922721.plateupsave")]
        [InlineData("SaveBlob")]
        [InlineData("fsim_status.txt")]
        public void PlateUp_SecondReport_PreferencesAndOldBlob_AreNotCovered(string blob)
        {
            var toNonXbox = PlateUpSecondReport().ToNonXbox(new XboxFile("SaveContainer", "Game Save", blob));

            Assert.Equal(Outcome.NoTranslation, toNonXbox.Outcome);
        }

        #endregion

        #region Warhammer 40,000: Rogue Trader (#276)

        private static TranslationSimulator RogueTrader()
        {
            // The tables posted in #276. Each Game Pass save is a container named with its kind and an
            // ID, second name Autosave1 and the like, holding header.json, header.png, highres.png and
            // zip0. The Steam version keeps one .zks file for each save.
            var saves = new[]
            {
                new[] { "Auto_c1ee9fa1fd62474e8ceac14551356b87", "Autosave1" },
                new[] { "Auto_f37aca6e1d9b4e5a8e10a64eab33197f", "Autosave2" },
                new[] { "Quick_9b122433953b46e6a4b56d1e66963851", "Quicksave2" },
                new[] { "Quick_d8fbc85c0e6a4dd5893a5fefcc996863", "Quicksave1" }
            };
            var xboxFiles = saves.SelectMany(save => new[] { "header.json", "header.png", "highres.png", "zip0" }.Select(blob => new XboxFile(save[0], save[1], blob)))
                                 .Concat(new[] { new XboxFile("settings", "Game Settings", "settings"), new XboxFile("settings-PC", "Game Settings", "settings-PC") })
                                 .ToArray();
            var nonXboxFiles = new[] { "Auto_1.zks", "Auto_2.zks" };

            return new TranslationSimulator(Profile("RogueTrader"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("Auto_c1ee9fa1fd62474e8ceac14551356b87", "Autosave1", "Auto_1.zks")]
        [InlineData("Auto_f37aca6e1d9b4e5a8e10a64eab33197f", "Autosave2", "Auto_2.zks")]
        public void RogueTrader_SaveOnBothSides_MapsBothWays(string container, string secondName, string path)
        {
            TranslationSimulator game = RogueTrader();

            var toNonXbox = game.ToNonXbox(new XboxFile(container, secondName, "zip0"));
            var toXbox = game.ToXbox(path);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(container + " | " + secondName + " | zip0", toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("Quick_9b122433953b46e6a4b56d1e66963851", "Quicksave2", "Quick_2.zks")]
        [InlineData("Quick_d8fbc85c0e6a4dd5893a5fefcc996863", "Quicksave1", "Quick_1.zks")]
        public void RogueTrader_Quicksave_IsCreatedOnSteam(string container, string secondName, string path)
        {
            var toNonXbox = RogueTrader().ToNonXbox(new XboxFile(container, secondName, "zip0"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.RelativePath);
        }

        [Theory]
        [InlineData("header.json")]
        [InlineData("header.png")]
        [InlineData("highres.png")]
        public void RogueTrader_HeaderAndPictures_AreLeftAlone(string blob)
        {
            Assert.Equal(Outcome.NoTranslation, RogueTrader().ToNonXbox(new XboxFile("Auto_c1ee9fa1fd62474e8ceac14551356b87", "Autosave1", blob)).Outcome);
        }

        [Fact]
        public void RogueTrader_Settings_AreLeftAlone()
        {
            Assert.Equal(Outcome.NoTranslation, RogueTrader().ToNonXbox(new XboxFile("settings", "Game Settings", "settings")).Outcome);
        }

        #endregion

        #region FINAL FANTASY RESONANCE DEMO (#281)

        private static TranslationSimulator FinalFantasyResonanceDemo()
        {
            // The tables posted in #281. Each Game Pass container is named after a Steam file without its
            // .sav, twice, and holds one blob, Data. The input and option settings are left out.
            var xboxFiles = new[]
            {
                new XboxFile("EnhancedInputUserSettings", "EnhancedInputUserSettings", "Data"),
                new XboxFile("GameSaveData0", "GameSaveData0", "Data")
            };
            var nonXboxFiles = new[] { "EnhancedInputUserSettings.sav", "GameSaveData0.sav", "GameSaveData1.sav", "OptionSaveData.sav", "steam_autocloud.vdf" };

            return new TranslationSimulator(Profile("FinalFantasyResonanceDemo"), xboxFiles, nonXboxFiles);
        }

        [Fact]
        public void FinalFantasyResonanceDemo_SaveOnBothSides_MapsBothWays()
        {
            TranslationSimulator game = FinalFantasyResonanceDemo();

            var toXbox = game.ToXbox("GameSaveData0.sav");
            var toNonXbox = game.ToNonXbox(new XboxFile("GameSaveData0", "GameSaveData0", "Data"));

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("GameSaveData0 | GameSaveData0 | Data", toXbox.XboxFile.ToString());
            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("GameSaveData0.sav", toNonXbox.RelativePath);
        }

        [Fact]
        public void FinalFantasyResonanceDemo_SteamOnlySlot_CanHaveAContainerMade()
        {
            Assert.Equal(Outcome.NoContainer, FinalFantasyResonanceDemo().ToXbox("GameSaveData1.sav").Outcome);

            string problem;
            string[] names = Profile("FinalFantasyResonanceDemo").Single().NewContainerNames("GameSaveData1.sav", TranslationSimulator.XboxProfileID, out problem);
            Assert.Equal(new[] { "GameSaveData1", "GameSaveData1" }, names);
        }

        [Theory]
        [InlineData("EnhancedInputUserSettings.sav")]
        [InlineData("OptionSaveData.sav")]
        [InlineData("steam_autocloud.vdf")]
        public void FinalFantasyResonanceDemo_SettingsAndSteamFiles_AreLeftAlone(string path)
        {
            Assert.Equal(Outcome.NoTranslation, FinalFantasyResonanceDemo().ToXbox(path).Outcome);
        }

        [Fact]
        public void FinalFantasyResonanceDemo_XboxSettings_AreLeftAlone()
        {
            Assert.Equal(Outcome.NoTranslation, FinalFantasyResonanceDemo().ToNonXbox(new XboxFile("EnhancedInputUserSettings", "EnhancedInputUserSettings", "Data")).Outcome);
        }

        #endregion

        #region Cyberpunk 2077 (#282)

        private static TranslationSimulator Cyberpunk2077()
        {
            // Part of the tables posted in #282. Each Game Pass save is a container Save-<slot>, second name
            // <slot>:<32 hex digits>, holding a blob named after the slot, metadata.9.json, screenshot.png
            // and, for autosaves, reserved. The Steam version keeps a folder per slot with sav.dat,
            // metadata.9.json and screenshot.png. Some Steam folders were listed with metadata only.
            var saves = new[]
            {
                new[] { "AutoSave-0", "c8eff380578506a4042dd039fe650a49" },
                new[] { "AutoSave-14", "0f9f2d58389fc6b4707d1a3a1ad6e3e8" },
                new[] { "EndGameSave-0", "657e8ad97f5f77808b5a0033177aef2f" },
                new[] { "ManualSave-2", "daf7a562b6bba97f13c64dac509f9cf6" },
                new[] { "ManualSave-4", "1753a31d07b2ed8fb1b5fd984d411efd" },
                new[] { "PointOfNoReturnSave-5", "745cb14860f4de73dd06eb3f316c4930" }
            };
            var xboxFiles = saves.SelectMany(save => new[] { save[0], "metadata.9.json", "reserved", "screenshot.png" }
                                     .Select(blob => new XboxFile("Save-" + save[0], save[0] + ":" + save[1], blob)))
                                 .Concat(new[]
                                 {
                                     new XboxFile("Save-QuickSave-Reserved", "QuickSave-:f1305d5afd73b0ea29b8eefa1952c376", "reserved"),
                                     new XboxFile("ScreenshotsIds", "ScreenshotsIds", "ScreenshotsPackedIds"),
                                     new XboxFile("Settings", "Settings", "settings.json"),
                                     new XboxFile("SettingsWinGDK", "SettingsWinGDK", "settings.json"),
                                     new XboxFile("UserFile", "UserFile", "user.gls")
                                 })
                                 .ToArray();
            var nonXboxFiles = new[]
            {
                "EnabledMods.json", "EnabledModsWinGDK.json", "HDRUserSettings.json", "steam_autocloud.vdf", "user.gls",
                "AutoSave-0\\metadata.9.json", "AutoSave-0\\sav.dat", "AutoSave-0\\screenshot.png",
                "AutoSave-11\\metadata.9.json", "AutoSave-13\\metadata.9.json", "AutoSave-14\\metadata.9.json",
                "AutoSave-16\\metadata.9.json", "AutoSave-19\\metadata.9.json",
                "AutoSave-9\\metadata.9.json", "AutoSave-9\\screenshot.png",
                "ManualSave-0\\metadata.9.json", "ManualSave-0\\sav.dat", "ManualSave-0\\screenshot.png",
                "ManualSave-2\\metadata.9.json", "ManualSave-2\\sav.dat", "ManualSave-2\\screenshot.png",
                "ManualSave-3\\metadata.9.json", "ManualSave-3\\sav.dat", "ManualSave-3\\screenshot.png"
            };

            return new TranslationSimulator(Profile("Cyberpunk2077"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("AutoSave-0", "c8eff380578506a4042dd039fe650a49", "AutoSave-0", "sav.dat")]
        [InlineData("AutoSave-0", "c8eff380578506a4042dd039fe650a49", "metadata.9.json", "metadata.9.json")]
        [InlineData("ManualSave-2", "daf7a562b6bba97f13c64dac509f9cf6", "ManualSave-2", "sav.dat")]
        [InlineData("ManualSave-2", "daf7a562b6bba97f13c64dac509f9cf6", "screenshot.png", "screenshot.png")]
        public void Cyberpunk2077_FileOnBothSides_MapsBothWays(string slot, string hash, string blob, string file)
        {
            TranslationSimulator game = Cyberpunk2077();
            string path = slot + "\\" + file;
            var xboxFile = new XboxFile("Save-" + slot, slot + ":" + hash, blob);

            var toNonXbox = game.ToNonXbox(xboxFile);
            var toXbox = game.ToXbox(path);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(xboxFile.ToString(), toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("ManualSave-4", "1753a31d07b2ed8fb1b5fd984d411efd", "ManualSave-4", "ManualSave-4\\sav.dat")]
        [InlineData("ManualSave-4", "1753a31d07b2ed8fb1b5fd984d411efd", "metadata.9.json", "ManualSave-4\\metadata.9.json")]
        [InlineData("EndGameSave-0", "657e8ad97f5f77808b5a0033177aef2f", "EndGameSave-0", "EndGameSave-0\\sav.dat")]
        [InlineData("PointOfNoReturnSave-5", "745cb14860f4de73dd06eb3f316c4930", "screenshot.png", "PointOfNoReturnSave-5\\screenshot.png")]
        [InlineData("AutoSave-14", "0f9f2d58389fc6b4707d1a3a1ad6e3e8", "AutoSave-14", "AutoSave-14\\sav.dat")]
        public void Cyberpunk2077_XboxOnlyFile_IsCreatedInTheSlotsFolder(string slot, string hash, string blob, string path)
        {
            var toNonXbox = Cyberpunk2077().ToNonXbox(new XboxFile("Save-" + slot, slot + ":" + hash, blob));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.RelativePath);
        }

        [Fact]
        public void Cyberpunk2077_SlotFolderOnSteam_MatchesOnlyItsOwnContainer()
        {
            // AutoSave-1 must not be taken for AutoSave-14, nor AutoSave-14 for AutoSave-1.
            var toNonXbox = Cyberpunk2077().ToNonXbox(new XboxFile("Save-AutoSave-14", "AutoSave-14:0f9f2d58389fc6b4707d1a3a1ad6e3e8", "metadata.9.json"));

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("AutoSave-14\\metadata.9.json", toNonXbox.RelativePath);
        }

        [Fact]
        public void Cyberpunk2077_SteamOnlySlot_HasNoContainerToName()
        {
            // A new container's second name ends in an ID the tool cannot know, so none can be made.
            Assert.Equal(Outcome.NoContainer, Cyberpunk2077().ToXbox("ManualSave-0\\sav.dat").Outcome);

            string problem;
            Assert.Null(Profile("Cyberpunk2077").First().NewContainerNames("ManualSave-0\\sav.dat", TranslationSimulator.XboxProfileID, out problem));
        }

        [Theory]
        [InlineData("Save-AutoSave-0", "AutoSave-0:c8eff380578506a4042dd039fe650a49", "reserved")]
        [InlineData("Save-QuickSave-Reserved", "QuickSave-:f1305d5afd73b0ea29b8eefa1952c376", "reserved")]
        [InlineData("ScreenshotsIds", "ScreenshotsIds", "ScreenshotsPackedIds")]
        [InlineData("Settings", "Settings", "settings.json")]
        [InlineData("UserFile", "UserFile", "user.gls")]
        public void Cyberpunk2077_OtherXboxFiles_AreLeftAlone(string container1, string container2, string blob)
        {
            Assert.Equal(Outcome.NoTranslation, Cyberpunk2077().ToNonXbox(new XboxFile(container1, container2, blob)).Outcome);
        }

        [Theory]
        [InlineData("user.gls")]
        [InlineData("EnabledMods.json")]
        [InlineData("HDRUserSettings.json")]
        [InlineData("steam_autocloud.vdf")]
        public void Cyberpunk2077_OtherSteamFiles_AreLeftAlone(string path)
        {
            Assert.Equal(Outcome.NoTranslation, Cyberpunk2077().ToXbox(path).Outcome);
        }

        // #299 copies the other way, into the Game Pass version.

        private static TranslationSimulator Cyberpunk2077ToGamePass()
        {
            // The tables posted in #299. The Game Pass save has two slots, AutoSave-0 and ManualSave-0.
            // The other store's folder holds 25 saves, each a folder with the same three files.
            var xboxFiles = new[]
            {
                new XboxFile("Save-AutoSave-0", "AutoSave-0:2f4e2b25559ec851b2194d96c7b8abe7", "AutoSave-0"),
                new XboxFile("Save-AutoSave-0", "AutoSave-0:2f4e2b25559ec851b2194d96c7b8abe7", "metadata.9.json"),
                new XboxFile("Save-AutoSave-0", "AutoSave-0:2f4e2b25559ec851b2194d96c7b8abe7", "reserved"),
                new XboxFile("Save-AutoSave-0", "AutoSave-0:2f4e2b25559ec851b2194d96c7b8abe7", "screenshot.png"),
                new XboxFile("Save-ManualSave-0", "ManualSave-0:77c0dda04cfdfdf18fa82761535a3b82", "ManualSave-0"),
                new XboxFile("Save-ManualSave-0", "ManualSave-0:77c0dda04cfdfdf18fa82761535a3b82", "metadata.9.json"),
                new XboxFile("Save-ManualSave-0", "ManualSave-0:77c0dda04cfdfdf18fa82761535a3b82", "screenshot.png"),
                new XboxFile("Save-QuickSave-Reserved", "QuickSave-:f1305d5afd73b0ea29b8eefa1952c376", "reserved"),
                new XboxFile("SettingsWinGDK", "SettingsWinGDK", "reserved"),
                new XboxFile("SettingsWinGDK", "SettingsWinGDK", "settings.json"),
                new XboxFile("UserFile", "UserFile", "reserved"),
                new XboxFile("UserFile", "UserFile", "user.gls")
            };
            var slots = Enumerable.Range(0, 20).Select(n => "AutoSave-" + n)
                                  .Concat(new[] { "EndGameSave-0", "ManualSave-1", "PointOfNoReturnSave-0", "PointOfNoReturnSave-1", "PointOfNoReturnSave-2" });
            var nonXboxFiles = slots.SelectMany(slot => new[] { "metadata.9.json", "sav.dat", "screenshot.png" }.Select(file => slot + "\\" + file))
                                    .ToArray();

            return new TranslationSimulator(Profile("Cyberpunk2077"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("sav.dat", "AutoSave-0")]
        [InlineData("metadata.9.json", "metadata.9.json")]
        [InlineData("screenshot.png", "screenshot.png")]
        public void Cyberpunk2077_ToGamePass_SlotOnBothSides_GoesIntoItsContainer(string file, string blob)
        {
            var toXbox = Cyberpunk2077ToGamePass().ToXbox("AutoSave-0\\" + file);

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("Save-AutoSave-0 | AutoSave-0:2f4e2b25559ec851b2194d96c7b8abe7 | " + blob, toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("ManualSave-1\\sav.dat")]
        [InlineData("AutoSave-1\\sav.dat")]
        [InlineData("PointOfNoReturnSave-2\\metadata.9.json")]
        public void Cyberpunk2077_ToGamePass_SlotOnlyOnPC_HasNoContainerToGoInto(string path)
        {
            // ManualSave-1 is not ManualSave-0, and AutoSave-1 is not AutoSave-0.
            Assert.Equal(Outcome.NoContainer, Cyberpunk2077ToGamePass().ToXbox(path).Outcome);
        }

        #endregion

        #region Well Dweller (#287)

        private static readonly XboxFile WellDwellerXboxSave = new XboxFile("root/WELLDWELLER", "root/WELLDWELLER", "blob.sav");

        private static TranslationSimulator WellDweller(params string[] extraSteamFiles)
        {
            // The tables posted in #287. The Game Pass save is one container, root/WELLDWELLER twice,
            // holding one blob, blob.sav. The Steam version keeps WellDweller1.sav and Settings.sav.
            // The one blob is paired with the save file, and the settings are left out.
            var xboxFiles = new[] { WellDwellerXboxSave };
            var nonXboxFiles = new[] { "Settings.sav", "WellDweller1.sav" }.Concat(extraSteamFiles).ToArray();

            return new TranslationSimulator(Profile("WellDweller"), xboxFiles, nonXboxFiles);
        }

        [Fact]
        public void WellDweller_Save_MapsBothWays()
        {
            TranslationSimulator game = WellDweller();

            var toNonXbox = game.ToNonXbox(WellDwellerXboxSave);
            var toXbox = game.ToXbox("WellDweller1.sav");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("WellDweller1.sav", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("root/WELLDWELLER | root/WELLDWELLER | blob.sav", toXbox.XboxFile.ToString());
        }

        [Fact]
        public void WellDweller_Settings_AreLeftAlone()
        {
            Assert.Equal(Outcome.NoTranslation, WellDweller().ToXbox("Settings.sav").Outcome);
        }

        [Fact]
        public void WellDweller_ASecondSteamSave_IsLeftAlone()
        {
            // The Xbox save holds one blob, so only the one Steam save the tables show is paired with it.
            Assert.Equal(Outcome.NoTranslation, WellDweller("WellDweller2.sav").ToXbox("WellDweller2.sav").Outcome);
        }

        #endregion

        #region Palworld, every world (#286)

        private static readonly string[] PalworldXboxWorlds = { "48CF5B2042E2165486FC6E8D334171BC", "797B4E9B47DA5BF152B6ACA083E0AFCC", "8C5B451A4F03D5AD187CE0B59B3C835C" };
        private const string PalworldSteamOwnWorld = "40337ABF423B718C3A0D58AF54D49273";

        private static TranslationSimulator PalworldEveryWorld()
        {
            // The tables posted in #286. Each of the three Game Pass worlds has five containers, and
            // three backup copies of them marked Slot1 to Slot3, each holding one Data blob. The Steam
            // version keeps a world as a folder named after its ID, with backups in a folder of its own.
            // The Steam folder holds one world of its own, and none of the three from Game Pass.
            string[] parts = { "-Level-01", "-LevelMeta", "-LocalData", "-Players-" + PalworldPlayer };
            var xboxFiles = PalworldXboxWorlds
                .SelectMany(world => new[] { "", "-Slot1", "-Slot2", "-Slot3" }.SelectMany(slot => parts.Select(part => world + slot + part)))
                .Concat(PalworldXboxWorlds.Select(world => world + "-WorldOption"))
                .Concat(new[] { "GDKBackupTimestamps", "GlobalPalStorage", "UserOption" })
                .Select(c => new XboxFile(c, c, "Data"))
                .ToArray();
            var nonXboxFiles = new[]
            {
                "steam_autocloud.vdf",
                PalworldSteamOwnWorld + "\\Level.sav",
                PalworldSteamOwnWorld + "\\LevelMeta.sav",
                PalworldSteamOwnWorld + "\\LocalData.sav",
                PalworldSteamOwnWorld + "\\WorldOption.sav",
                PalworldSteamOwnWorld + "\\backup\\local\\2026.10.26-17.55.34\\LocalData.sav",
                PalworldSteamOwnWorld + "\\backup\\world\\2026.10.26-17.56.15\\Level.sav",
                PalworldSteamOwnWorld + "\\backup\\world\\2026.10.26-17.56.15\\Players\\" + PalworldPlayer + ".sav",
                PalworldSteamOwnWorld + "\\Players\\" + PalworldPlayer + ".sav"
            };
            return new TranslationSimulator(Profile("PalworldEveryWorld"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData(0, "-Level-01", "\\Level.sav")]
        [InlineData(0, "-LevelMeta", "\\LevelMeta.sav")]
        [InlineData(1, "-LocalData", "\\LocalData.sav")]
        [InlineData(1, "-WorldOption", "\\WorldOption.sav")]
        [InlineData(2, "-Players-" + PalworldPlayer, "\\Players\\" + PalworldPlayer + ".sav")]
        public void PalworldEveryWorld_GamePassWorld_GoesToAFolderOfTheSameID(int world, string containerSuffix, string steamSuffix)
        {
            string container = PalworldXboxWorlds[world] + containerSuffix;

            var toNonXbox = PalworldEveryWorld().ToNonXbox(new XboxFile(container, container, "Data"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(PalworldXboxWorlds[world] + steamSuffix, toNonXbox.RelativePath);
        }

        [Theory]
        [InlineData("-Slot1-Level-01")]
        [InlineData("-Slot3-Players-" + PalworldPlayer)]
        [InlineData("-Level-02")]
        public void PalworldEveryWorld_BackupsAndFurtherParts_AreLeftAlone(string containerSuffix)
        {
            // Slot1 to Slot3 are backup copies. A Level-02 would be a second part of the world, which
            // copied on its own would make no whole Level.sav, so only a world in one part is paired.
            string container = PalworldXboxWorlds[0] + containerSuffix;
            Assert.Equal(Outcome.NoTranslation, PalworldEveryWorld().ToNonXbox(new XboxFile(container, container, "Data")).Outcome);
        }

        [Theory]
        [InlineData("GDKBackupTimestamps")]
        [InlineData("GlobalPalStorage")]
        [InlineData("UserOption")]
        public void PalworldEveryWorld_FilesOutsideTheWorlds_AreLeftAlone(string container)
        {
            Assert.Equal(Outcome.NoTranslation, PalworldEveryWorld().ToNonXbox(new XboxFile(container, container, "Data")).Outcome);
        }

        [Theory]
        [InlineData("\\Level.sav")]
        [InlineData("\\Players\\" + PalworldPlayer + ".sav")]
        public void PalworldEveryWorld_SteamWorld_HasNoContainersOnGamePass(string steamSuffix)
        {
            // The Steam world has no containers on Game Pass, so copying it that way asks to create them.
            Assert.Equal(Outcome.NoContainer, PalworldEveryWorld().ToXbox(PalworldSteamOwnWorld + steamSuffix).Outcome);
        }

        [Theory]
        [InlineData("steam_autocloud.vdf")]
        [InlineData(PalworldSteamOwnWorld + "\\backup\\world\\2026.10.26-17.56.15\\Level.sav")]
        [InlineData(PalworldSteamOwnWorld + "\\backup\\local\\2026.10.26-17.55.34\\LocalData.sav")]
        public void PalworldEveryWorld_SteamBackupsAndCloudFile_AreLeftAlone(string steamPath)
        {
            Assert.Equal(Outcome.NoTranslation, PalworldEveryWorld().ToXbox(steamPath).Outcome);
        }

        #endregion

        #region The Witcher 3: Wild Hunt – Game of the Year Edition (#305)

        private static TranslationSimulator Witcher3()
        {
            // Part of the tables posted in #305. Each Game Pass save is a container named after it, with
            // the first number of the name as its second name, holding the blobs con, meta, sav and scr.
            // The other store keeps each save as a .sav file with a .png beside it. No save has the same
            // name on both sides, so a save copied to Game Pass needs a container of its own.
            string[] containers =
            {
                "AutoSave_53db9_7ea49c00_5e8c9b7", "CheckPoint_55607_7ea4d400_521cee6",
                "ManualSave_55607_7ea4f400_36208f7", "ManualSave_55607_7ea4f400_3624441"
            };
            var xboxFiles = containers
                .SelectMany(c => new[] { "con", "meta", "sav", "scr" }.Select(blob => new XboxFile(c, c.Split('_')[1], blob)))
                .Concat(new[] { new XboxFile("input", "input", "str"), new XboxFile("settings", "settings", "str") })
                .ToArray();
            var nonXboxFiles = new[]
            {
                "ManualSave_100056_7e104000_3c6a2f4.png", "ManualSave_100056_7e104000_3c6a2f4.sav",
                "ManualSave_55607_7e103c00_5c805de.png", "ManualSave_55607_7e103c00_5c805de.sav",
                "ManualSave_fff7b_7e103c00_599d695.png", "ManualSave_fff7b_7e103c00_599d695.sav",
                "ready for kovir.png", "ready for kovir.sav"
            };
            return new TranslationSimulator(Profile("Witcher3"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("ManualSave_100056_7e104000_3c6a2f4", "100056")]
        [InlineData("ManualSave_55607_7e103c00_5c805de", "55607")]
        [InlineData("ManualSave_fff7b_7e103c00_599d695", "fff7b")]
        public void Witcher3_PCSave_GoesIntoANewContainerNamedAfterIt(string save, string id)
        {
            // ManualSave_55607_... on PC is not the Game Pass save ManualSave_55607_7ea4f400_..., though
            // both start with 55607.
            Assert.Equal(Outcome.NoContainer, Witcher3().ToXbox(save + ".sav").Outcome);

            string problem;
            string[] names = Profile("Witcher3").First().NewContainerNames(save + ".sav", TranslationSimulator.XboxProfileID, out problem);
            Assert.True(names != null, problem);
            Assert.Equal(new[] { save, id }, names);
        }

        [Theory]
        [InlineData("AutoSave_53db9_7ea49c00_5e8c9b7", "53db9")]
        [InlineData("CheckPoint_55607_7ea4d400_521cee6", "55607")]
        [InlineData("ManualSave_55607_7ea4f400_36208f7", "55607")]
        public void Witcher3_GamePassSave_BecomesASavFileOfTheSameName(string container, string id)
        {
            var toNonXbox = Witcher3().ToNonXbox(new XboxFile(container, id, "sav"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(container + ".sav", toNonXbox.RelativePath);
        }

        [Theory]
        [InlineData("ManualSave_55607_7ea4f400_36208f7", "55607", "con")]
        [InlineData("ManualSave_55607_7ea4f400_36208f7", "55607", "meta")]
        [InlineData("ManualSave_55607_7ea4f400_36208f7", "55607", "scr")]
        [InlineData("input", "input", "str")]
        [InlineData("settings", "settings", "str")]
        public void Witcher3_OtherXboxFiles_AreLeftAlone(string container1, string container2, string blob)
        {
            Assert.Equal(Outcome.NoTranslation, Witcher3().ToNonXbox(new XboxFile(container1, container2, blob)).Outcome);
        }

        [Theory]
        [InlineData("ManualSave_55607_7e103c00_5c805de.png")]
        [InlineData("ready for kovir.sav")]
        [InlineData("ready for kovir.png")]
        public void Witcher3_PicturesAndNamedSaves_AreLeftAlone(string path)
        {
            Assert.Equal(Outcome.NoTranslation, Witcher3().ToXbox(path).Outcome);
        }

        #endregion

        #region KINGDOM HEARTS -HD 1.5+2.5 ReMIX- (#308)

        // Taken out of testing after #308. The reporter copied KHFM_WW.png into the Game Pass
        // version, and the save was missing in the game. The tests stay as the record of what was
        // checked.

        private static readonly XboxFile KingdomHeartsKH1Save = new XboxFile("KH1SaveData/SAVE0.DAT", "KH1SaveData/SAVE0.DAT", "KH1SaveData/SAVE0.DAT");

        private static TranslationSimulator KingdomHeartsHD1525()
        {
            // The tables posted in #308. On Game Pass each game of the collection keeps a container
            // named <game>SaveData/SAVE0.DAT, with the same name three times. The Steam version keeps
            // a .png per game: KHFM_WW.png for Kingdom Hearts Final Mix, which is KH1. Only KH1 has a
            // save on both sides, so only it is paired.
            var xboxFiles = new[]
            {
                KingdomHeartsKH1Save,
                new XboxFile("KH1SaveData/TitleLaunchHistory.DAT", "KH1SaveData/TitleLaunchHistory.DAT", "KH1SaveData/TitleLaunchHistory.DAT"),
                new XboxFile("MareSaveData/SAVE0.DAT", "MareSaveData/SAVE0.DAT", "MareSaveData/SAVE0.DAT"),
                new XboxFile("MareSaveData/TitleLaunchHistory.DAT", "MareSaveData/TitleLaunchHistory.DAT", "MareSaveData/TitleLaunchHistory.DAT"),
                new XboxFile("config1525.dat", "config1525.dat", "config1525.dat")
            };
            var nonXboxFiles = new[] { "config1525.dat", "KH1.5+2.5_system_WW.png", "KHFM_WW.png", "KHIIFM_WW.png", "steam_autocloud.vdf" };

            return new TranslationSimulator(Profile("KingdomHeartsHD1525"), xboxFiles, nonXboxFiles);
        }

        [Fact]
        public void KingdomHeartsHD1525_KH1Save_MapsBothWays()
        {
            TranslationSimulator game = KingdomHeartsHD1525();

            var toXbox = game.ToXbox("KHFM_WW.png");
            var toNonXbox = game.ToNonXbox(KingdomHeartsKH1Save);

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(KingdomHeartsKH1Save.ToString(), toXbox.XboxFile.ToString());
            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("KHFM_WW.png", toNonXbox.RelativePath);
        }

        [Theory]
        [InlineData("KHIIFM_WW.png")]
        [InlineData("KH1.5+2.5_system_WW.png")]
        [InlineData("config1525.dat")]
        [InlineData("steam_autocloud.vdf")]
        public void KingdomHeartsHD1525_OtherSteamFiles_AreLeftAlone(string path)
        {
            // KH2's save has no container on Game Pass yet, and the system file and settings have no
            // counterpart there that the posted names show.
            Assert.Equal(Outcome.NoTranslation, KingdomHeartsHD1525().ToXbox(path).Outcome);
        }

        [Theory]
        [InlineData("KH1SaveData/TitleLaunchHistory.DAT")]
        [InlineData("MareSaveData/SAVE0.DAT")]
        [InlineData("config1525.dat")]
        public void KingdomHeartsHD1525_OtherXboxFiles_AreLeftAlone(string name)
        {
            Assert.Equal(Outcome.NoTranslation, KingdomHeartsHD1525().ToNonXbox(new XboxFile(name, name, name)).Outcome);
        }

        #endregion

        #region Terrible Lizards (#315)

        private static readonly XboxFile TerribleLizardsSave1 = new XboxFile("save1", "save1", "Data");

        private static TranslationSimulator TerribleLizards()
        {
            // The tables posted in #315. The Game Pass save is a container named save1, twice, holding
            // one blob, Data. The Steam version keeps Saved\SaveGames\save1.sav, beside settings, crash
            // reporter files and a shader cache, which are left out.
            var xboxFiles = new[] { TerribleLizardsSave1 };
            var nonXboxFiles = new[]
            {
                "Saved\\terrible_lizards_PCD3D_SM6.upipelinecache",
                "Saved\\Config\\CrashReportClient\\UECC-Windows-005130004897060F6902FEBF0F04A895\\CrashReportClient.ini",
                "Saved\\Config\\CrashReportClient\\UECC-WinGDK-C1C8B83542FA42FEE1F546995B4F2907\\CrashReportClient.ini",
                "Saved\\Config\\Windows\\GameUserSettings.ini",
                "Saved\\Config\\WinGDK\\GameUserSettings.ini",
                "Saved\\SaveGames\\save1.sav"
            };

            return new TranslationSimulator(Profile("TerribleLizards"), xboxFiles, nonXboxFiles);
        }

        [Fact]
        public void TerribleLizards_Save1_MapsBothWays()
        {
            TranslationSimulator game = TerribleLizards();

            var toXbox = game.ToXbox("Saved\\SaveGames\\save1.sav");
            var toNonXbox = game.ToNonXbox(TerribleLizardsSave1);

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(TerribleLizardsSave1.ToString(), toXbox.XboxFile.ToString());
            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("Saved\\SaveGames\\save1.sav", toNonXbox.RelativePath);
        }

        [Fact]
        public void TerribleLizards_SteamOnlySlot_CanHaveAContainerMade()
        {
            // No such slot was posted. It checks that the container names spell out one name.
            Assert.Equal(Outcome.NoContainer, TerribleLizards().ToXbox("Saved\\SaveGames\\save2.sav").Outcome);

            string problem;
            string[] names = Profile("TerribleLizards").Single().NewContainerNames("Saved\\SaveGames\\save2.sav", TranslationSimulator.XboxProfileID, out problem);
            Assert.True(names != null, problem);
            Assert.Equal(new[] { "save2", "save2" }, names);
        }

        [Theory]
        [InlineData("Saved\\terrible_lizards_PCD3D_SM6.upipelinecache")]
        [InlineData("Saved\\Config\\CrashReportClient\\UECC-Windows-005130004897060F6902FEBF0F04A895\\CrashReportClient.ini")]
        [InlineData("Saved\\Config\\Windows\\GameUserSettings.ini")]
        [InlineData("Saved\\Config\\WinGDK\\GameUserSettings.ini")]
        [InlineData("save1.sav")]
        public void TerribleLizards_OtherSteamFiles_AreLeftAlone(string path)
        {
            Assert.Equal(Outcome.NoTranslation, TerribleLizards().ToXbox(path).Outcome);
        }

        #endregion

        #region Escape the Backrooms (#318)

        private static XboxFile EscapeTheBackroomsContainer(string name)
        {
            return new XboxFile(name, name, "Data");
        }

        private static TranslationSimulator EscapeTheBackrooms()
        {
            // The second set of tables posted in #318, from the Steam save folder. Each Game Pass file is a
            // container named after it, twice, holding one blob, Data. The Steam version keeps <name>.sav.
            // Only the saves are paired: MAINSAVE and the MULTIPLAYER_ runs, not the settings or the list
            // of blocked players.
            var xboxFiles = new[] { "BlockedPlayers", "CostumeSettings", "GameSettings_SaveSlot", "MAINSAVE", "MULTIPLAYER_GENSAVE1_Normal", "MULTIPLAYER_Solo_Easy" }
                .Select(EscapeTheBackroomsContainer).ToArray();
            var nonXboxFiles = new[] { "BlockedPlayers.sav", "GameSettings_SaveSlot.sav", "MAINSAVE.sav", "MULTIPLAYER_GENSAVE0_Normal.sav", "steam_autocloud.vdf" };

            return new TranslationSimulator(Profile("EscapeTheBackrooms"), xboxFiles, nonXboxFiles);
        }

        [Fact]
        public void EscapeTheBackrooms_MainSave_MapsBothWays()
        {
            TranslationSimulator game = EscapeTheBackrooms();

            var toNonXbox = game.ToNonXbox(EscapeTheBackroomsContainer("MAINSAVE"));
            var toXbox = game.ToXbox("MAINSAVE.sav");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("MAINSAVE.sav", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(EscapeTheBackroomsContainer("MAINSAVE").ToString(), toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("MULTIPLAYER_GENSAVE1_Normal")]
        [InlineData("MULTIPLAYER_Solo_Easy")]
        public void EscapeTheBackrooms_GamePassOnlySave_BecomesASavFileOfTheSameName(string name)
        {
            var toNonXbox = EscapeTheBackrooms().ToNonXbox(EscapeTheBackroomsContainer(name));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(name + ".sav", toNonXbox.RelativePath);
        }

        [Fact]
        public void EscapeTheBackrooms_SteamOnlySave_GetsAContainerOfItsName()
        {
            Assert.Equal(Outcome.NoContainer, EscapeTheBackrooms().ToXbox("MULTIPLAYER_GENSAVE0_Normal.sav").Outcome);

            string problem;
            string[] names = Profile("EscapeTheBackrooms").Single().NewContainerNames("MULTIPLAYER_GENSAVE0_Normal.sav", TranslationSimulator.XboxProfileID, out problem);
            Assert.True(names != null, problem);
            Assert.Equal(new[] { "MULTIPLAYER_GENSAVE0_Normal", "MULTIPLAYER_GENSAVE0_Normal" }, names);
        }

        [Theory]
        [InlineData("BlockedPlayers")]
        [InlineData("CostumeSettings")]
        [InlineData("GameSettings_SaveSlot")]
        public void EscapeTheBackrooms_SettingsOnGamePass_AreLeftAlone(string name)
        {
            Assert.Equal(Outcome.NoTranslation, EscapeTheBackrooms().ToNonXbox(EscapeTheBackroomsContainer(name)).Outcome);
        }

        [Theory]
        [InlineData("BlockedPlayers.sav")]
        [InlineData("GameSettings_SaveSlot.sav")]
        [InlineData("steam_autocloud.vdf")]
        public void EscapeTheBackrooms_SettingsOnSteam_AreLeftAlone(string path)
        {
            Assert.Equal(Outcome.NoTranslation, EscapeTheBackrooms().ToXbox(path).Outcome);
        }

        #endregion

        #region Like a Dragon: Pirate Yakuza in Hawaii (#326)

        // Taken out of testing after #326. The reporter copied the saves from Game Pass to Steam with this
        // translation, and the Steam version loaded none of them; an earlier copy of their own gave a black
        // screen. The tests stay as the record of what was checked.

        // The same studio's scheme as Infinite Wealth (#145): a container per slot holding a data and an icon blob.
        private const string PirateYakuzaSave001 = "5803050378bf0100402690014300ee05ac020000";
        private const string PirateYakuzaSave002 = "5803050355d10100ffe104068600260687020000";

        private static TranslationSimulator PirateYakuza()
        {
            // Container Name 2 is a long value that differs for every save.
            var slots = new Dictionary<string, string>
            {
                { "save001", PirateYakuzaSave001 },
                { "save002", PirateYakuzaSave002 },
                { "save031", "5803050361d80100ffe104068600260687020000" },
                { "save032", "58030503f5dd01001882ba068600330687020000" },
                { "save033", "5803050332cb0100402690018600330687020000" }
            };
            var xboxFiles = slots.SelectMany(s => new[] { new XboxFile("save/" + s.Key + "/data.sav", s.Value, "data"), new XboxFile("save/" + s.Key + "/data.sav", s.Value, "icon") })
                                 .Concat(new[] { new XboxFile("save/system/data.sys", "displayName", "data") })
                                 .ToArray();
            var nonXboxFiles = new[]
            {
                "steam_autocloud.vdf", "save001\\data.sav", "save001\\save001_icon0.dds", "save031\\data.sav", "save031\\save031_icon0.dds",
                "save032\\data.sav", "save032\\save032_icon0.dds", "system\\data.sys"
            };
            return new TranslationSimulator(Profile("LikeADragonPirateYakuza"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("save/save001/data.sav", PirateYakuzaSave001, "data", "save001\\data.sav")]
        [InlineData("save/save001/data.sav", PirateYakuzaSave001, "icon", "save001\\save001_icon0.dds")]
        [InlineData("save/save031/data.sav", "5803050361d80100ffe104068600260687020000", "data", "save031\\data.sav")]
        [InlineData("save/save032/data.sav", "58030503f5dd01001882ba068600330687020000", "icon", "save032\\save032_icon0.dds")]
        [InlineData("save/system/data.sys", "displayName", "data", "system\\data.sys")]
        public void PirateYakuza_FileOnBothSides_MapsBothWays(string container1, string container2, string fileID, string steamPath)
        {
            TranslationSimulator game = PirateYakuza();

            var toNonXbox = game.ToNonXbox(new XboxFile(container1, container2, fileID));
            var toXbox = game.ToXbox(steamPath);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(steamPath, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(container1, toXbox.XboxFile.ContainerName1);
            Assert.Equal(container2, toXbox.XboxFile.ContainerName2);
            Assert.Equal(fileID, toXbox.XboxFile.FileID);
        }

        [Theory]
        [InlineData("data", "save002\\data.sav")]
        [InlineData("icon", "save002\\save002_icon0.dds")]
        public void PirateYakuza_XboxOnlySlot_IsCreatedInItsOwnFolder(string fileID, string expectedPath)
        {
            var result = PirateYakuza().ToNonXbox(new XboxFile("save/save002/data.sav", PirateYakuzaSave002, fileID));

            Assert.Equal(Outcome.NewFile, result.Outcome);
            Assert.Equal(expectedPath, result.PathOnDisk);
        }

        [Fact]
        public void PirateYakuza_SteamCloudFile_IsNotCovered()
        {
            Assert.Equal(Outcome.NoTranslation, PirateYakuza().ToXbox("steam_autocloud.vdf").Outcome);
        }

        [Fact]
        public void PirateYakuza_SlotWithNoXboxContainer_CannotBeCopiedToXbox()
        {
            // Not in the posted tables: a slot saved only on Steam.
            Assert.Equal(Outcome.NoContainer, PirateYakuza().ToXbox("save050\\data.sav").Outcome);
        }

        #endregion

        #region The Outlast Trials (#333)

        // Taken out of testing after #333. The reporter copied both files from Steam into the Game Pass
        // version with the game and the Xbox app closed, and the game used neither. The tests stay as the
        // record of what was checked.

        // TranslationSimulator.XboxProfileID, 0009000000000001, as a decimal number.
        private const string OutlastTrialsXboxID = "2533274790395905";

        private static XboxFile OutlastTrialsContainer(string name)
        {
            return new XboxFile(name + "-" + OutlastTrialsXboxID, name + "-" + OutlastTrialsXboxID, "Data");
        }

        private static TranslationSimulator OutlastTrials()
        {
            // The tables posted in #333, with the reporter's Xbox ID in the container names replaced by the
            // simulator's. Game Pass keeps a container <name>-<Xbox ID as a decimal number>, twice, holding one
            // blob, Data. Steam keeps <name>-<SteamID64>.sav, beside steam_autocloud.vdf.
            var xboxFiles = new[] { OutlastTrialsContainer("Preferences"), OutlastTrialsContainer("Profile") };
            var nonXboxFiles = new[] { "Preferences-76561198043514738.sav", "Profile-76561198043514738.sav", "steam_autocloud.vdf" };

            return new TranslationSimulator(Profile("TheOutlastTrials"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("Preferences")]
        [InlineData("Profile")]
        public void OutlastTrials_FileOnBothSides_MapsBothWays(string name)
        {
            TranslationSimulator game = OutlastTrials();

            var toXbox = game.ToXbox(name + "-76561198043514738.sav");
            var toNonXbox = game.ToNonXbox(OutlastTrialsContainer(name));

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(OutlastTrialsContainer(name).ToString(), toXbox.XboxFile.ToString());
            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(name + "-76561198043514738.sav", toNonXbox.RelativePath);
        }

        [Fact]
        public void OutlastTrials_AnotherSteamAccount_GoesToTheSameContainers()
        {
            // The Steam ID in the file name is not carried over, so any account's files go to this Xbox profile.
            var toXbox = OutlastTrials().ToXbox("Profile-76561198000000001.sav");

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(OutlastTrialsContainer("Profile").ToString(), toXbox.XboxFile.ToString());
        }

        [Fact]
        public void OutlastTrials_SteamCloudFile_IsNotCovered()
        {
            Assert.Equal(Outcome.NoTranslation, OutlastTrials().ToXbox("steam_autocloud.vdf").Outcome);
        }

        #endregion

        #region Battletoads (#334)

        private static readonly XboxFile BattletoadsSave = new XboxFile("SeasonOne", "SeasonOne", "GameSave");

        private static TranslationSimulator Battletoads()
        {
            // The tables posted in #334. Game Pass keeps one container, SeasonOne, twice, holding one blob,
            // GameSave. The Steam folder held only bkp\GameSave. A GameSave beside the bkp folder is the
            // other candidate, named in the reply.
            var xboxFiles = new[] { BattletoadsSave };
            var nonXboxFiles = new[] { "bkp\\GameSave" };

            return new TranslationSimulator(Profile("Battletoads"), xboxFiles, nonXboxFiles);
        }

        [Fact]
        public void Battletoads_Save_MapsBothWays()
        {
            TranslationSimulator game = Battletoads();

            var toNonXbox = game.ToNonXbox(BattletoadsSave);
            var toXbox = game.ToXbox("bkp\\GameSave");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("bkp\\GameSave", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(BattletoadsSave.ToString(), toXbox.XboxFile.ToString());
        }

        [Fact]
        public void Battletoads_GameSaveOutsideTheBackupFolder_IsNotCovered()
        {
            Assert.Equal(Outcome.NoTranslation, Battletoads().ToXbox("GameSave").Outcome);
        }

        #endregion

        #region State of Decay 2 (#339)

        private static XboxFile StateOfDecay2Blob(string name)
        {
            return new XboxFile("UE4DefaultSaveGameContainer", "StateOfDecay2", "Release/v2/" + name);
        }

        private static TranslationSimulator StateOfDecay2()
        {
            // The tables posted in #339, with paths relative to the Steam profile's folder,
            // %LOCALAPPDATA%\StateOfDecay2\Saved\Steam\<SteamID64>\. Game Pass keeps one container,
            // UE4DefaultSaveGameContainer and StateOfDecay2, holding Release/v2/SaveGame_Vanilla_0 and
            // Release/v2/SaveUser. Steam keeps the same names with .sav, one folder further down, in a folder
            // named with a number, 2535452887542598 in the paste.
            var xboxFiles = new[] { StateOfDecay2Blob("SaveGame_Vanilla_0"), StateOfDecay2Blob("SaveUser") };
            var nonXboxFiles = new[]
            {
                "steam_autocloud.vdf",
                "2535452887542598\\Release\\v2\\SaveGame_Vanilla_0.sav",
                "2535452887542598\\Release\\v2\\SaveUser.sav"
            };

            return new TranslationSimulator(Profile("StateOfDecay2"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("SaveGame_Vanilla_0")]
        [InlineData("SaveUser")]
        public void StateOfDecay2_FileOnBothSides_MapsBothWays(string name)
        {
            TranslationSimulator game = StateOfDecay2();

            var toXbox = game.ToXbox("2535452887542598\\Release\\v2\\" + name + ".sav");
            var toNonXbox = game.ToNonXbox(StateOfDecay2Blob(name));

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(StateOfDecay2Blob(name).ToString(), toXbox.XboxFile.ToString());
            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("2535452887542598\\Release\\v2\\" + name + ".sav", toNonXbox.RelativePath);
        }

        [Fact]
        public void StateOfDecay2_AnotherSlot_GoesIntoTheSameContainer()
        {
            var toXbox = StateOfDecay2().ToXbox("2535452887542598\\Release\\v2\\SaveGame_Vanilla_1.sav");

            Assert.Equal(Outcome.NewFile, toXbox.Outcome);
            Assert.Equal("Release/v2/SaveGame_Vanilla_1", toXbox.NewFileID);
        }

        [Fact]
        public void StateOfDecay2_SteamCloudFile_IsNotCovered()
        {
            Assert.Equal(Outcome.NoTranslation, StateOfDecay2().ToXbox("steam_autocloud.vdf").Outcome);
        }

        #endregion

        #region PowerWash Simulator 2 (#341)

        private static readonly XboxFile PowerWashSimulator2Player = new XboxFile("0", "0", "Player.sav.0");

        private static TranslationSimulator PowerWashSimulator2()
        {
            // The tables posted in #341. Game Pass keeps a container 0, twice, holding Player.sav.0, a container
            // per job such as 0T1removalvan holding Timelapse.sav.0, and Preferences holding FuturPlayerPrefs.0.
            // Steam keeps 0\player.sav, 0j1removalvan\timelapse.sav and washmaps.sav, and
            // preferences\futurplayerprefs. Only the player file is covered: the job folders are named
            // differently on the two sides (0T1 and 0j1), and the preferences are settings.
            var xboxFiles = new[]
            {
                PowerWashSimulator2Player,
                new XboxFile("0T1removalvan", "0T1removalvan", "Timelapse.sav.0"),
                new XboxFile("Preferences", "Preferences", "FuturPlayerPrefs.0")
            };
            var nonXboxFiles = new[] { "0\\player.sav", "0j1removalvan\\timelapse.sav", "0j1removalvan\\washmaps.sav", "preferences\\futurplayerprefs" };

            return new TranslationSimulator(Profile("PowerWashSimulator2"), xboxFiles, nonXboxFiles);
        }

        [Fact]
        public void PowerWashSimulator2_Player_MapsBothWays()
        {
            TranslationSimulator game = PowerWashSimulator2();

            var toNonXbox = game.ToNonXbox(PowerWashSimulator2Player);
            var toXbox = game.ToXbox("0\\player.sav");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("0\\player.sav", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(PowerWashSimulator2Player.ToString(), toXbox.XboxFile.ToString());
        }

        [Fact]
        public void PowerWashSimulator2_TimelapseAndPreferences_AreNotCovered()
        {
            TranslationSimulator game = PowerWashSimulator2();

            Assert.Equal(Outcome.NoTranslation, game.ToNonXbox(new XboxFile("0T1removalvan", "0T1removalvan", "Timelapse.sav.0")).Outcome);
            Assert.Equal(Outcome.NoTranslation, game.ToNonXbox(new XboxFile("Preferences", "Preferences", "FuturPlayerPrefs.0")).Outcome);
            Assert.Equal(Outcome.NoTranslation, game.ToXbox("0j1removalvan\\washmaps.sav").Outcome);
        }

        #endregion

        #region Star Wars Battlefront (#344)

        private static readonly XboxFile[] StarWarsBattlefrontXboxFiles =
        {
            new XboxFile("U4c410011", "Title Metadata", "SaveImage.xbx00"),
            new XboxFile("U4c410011", "Title Metadata", "TitleImage.xbx00"),
            new XboxFile("U4c410011", "Title Metadata", "TitleMeta.xbx00"),
            new XboxFile("U4c410011/1EB0B3B35174", "Profile: TTMSSS", "SaveMeta.xbx00"),
            new XboxFile("U4c410011/1EB0B3B35174", "Profile: TTMSSS", "profiles.dat00")
        };

        private static TranslationSimulator StarWarsBattlefront()
        {
            // The tables posted in #344. The Xbox 360 backward compatibility package keeps a container
            // U4c410011, Title Metadata, and one per saved game, U4c410011/1EB0B3B35174 with the save's
            // name as its second name. The reporter's folder holds the same files under the same names,
            // with each container a folder and its "/" written as "_".
            var nonXboxFiles = new[]
            {
                "U4c410011\\SaveImage.xbx00",
                "U4c410011\\TitleImage.xbx00",
                "U4c410011\\TitleMeta.xbx00",
                "U4c410011_1EB0B3B35174\\profiles.dat00",
                "U4c410011_1EB0B3B35174\\SaveMeta.xbx00"
            };

            return new TranslationSimulator(Profile("StarWarsBattlefront"), StarWarsBattlefrontXboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData(0, "U4c410011\\SaveImage.xbx00")]
        [InlineData(1, "U4c410011\\TitleImage.xbx00")]
        [InlineData(2, "U4c410011\\TitleMeta.xbx00")]
        [InlineData(3, "U4c410011_1EB0B3B35174\\SaveMeta.xbx00")]
        [InlineData(4, "U4c410011_1EB0B3B35174\\profiles.dat00")]
        public void StarWarsBattlefront_EveryFile_MapsBothWays(int xboxFile, string relativePath)
        {
            TranslationSimulator game = StarWarsBattlefront();
            XboxFile blob = StarWarsBattlefrontXboxFiles[xboxFile];

            var toNonXbox = game.ToNonXbox(blob);
            var toXbox = game.ToXbox(relativePath);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(relativePath, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(blob.ToString(), toXbox.XboxFile.ToString());
        }

        [Fact]
        public void StarWarsBattlefront_SavedGameTheXboxSaveLacks_HasNoContainer()
        {
            // The second name of a saved game's container is the save's own name, which the folder does not
            // give, so the translation finds that container but cannot make one.
            Assert.Equal(Outcome.NoContainer, StarWarsBattlefront().ToXbox("U4c410011_2AB0B3B35175\\SaveMeta.xbx00").Outcome);
        }

        #endregion

        #region Ball X Pit (#347, #352)

        private static readonly XboxFile BallXPitSave = new XboxFile("Balls_Saves", "Balls_Saves", "Save_Data");

        private static TranslationSimulator BallXPit()
        {
            // The tables posted in #347, from v.0.4.17, so with no sizes. Game Pass keeps one container,
            // Balls_Saves, twice, holding one blob, Save_Data. The Steam folder holds meta1.yankai and its
            // backup, saveslotinfo.balls, two logs and Steam's own file. #352 posted the same tables.
            // meta1.yankai was staged first. Copied into Save_Data on #352, the Game Pass version offered
            // only a new game, so the translation moved to saveslotinfo.balls, the other candidate named
            // in both replies.
            var xboxFiles = new[] { BallXPitSave };
            var nonXboxFiles = new[] { "meta1.yankai", "meta1_backup.yankai", "Player-prev.log", "Player.log", "saveslotinfo.balls", "steam_autocloud.vdf" };

            return new TranslationSimulator(Profile("BallXPit"), xboxFiles, nonXboxFiles);
        }

        [Fact]
        public void BallXPit_Save_MapsBothWays()
        {
            TranslationSimulator game = BallXPit();

            var toNonXbox = game.ToNonXbox(BallXPitSave);
            var toXbox = game.ToXbox("saveslotinfo.balls");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("saveslotinfo.balls", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(BallXPitSave.ToString(), toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("meta1.yankai")]
        [InlineData("meta1_backup.yankai")]
        [InlineData("Player-prev.log")]
        [InlineData("Player.log")]
        [InlineData("steam_autocloud.vdf")]
        public void BallXPit_OtherSteamFiles_AreNotCovered(string relativePath)
        {
            Assert.Equal(Outcome.NoTranslation, BallXPit().ToXbox(relativePath).Outcome);
        }

        [Fact]
        public void BallXPit_DotInTheName_IsNotAnyCharacter()
        {
            Assert.Equal(Outcome.NoTranslation, BallXPit().ToXbox("saveslotinfoxballs").Outcome);
        }

        #endregion
        #region Banishers: Ghosts of New Eden (#359)

        private static TranslationSimulator Banishers()
        {
            // The tables posted in #359, from v.0.4.17, so with no sizes. Game Pass keeps a container per
            // save, named BNS and a number, twice, holding one blob, Data, and two settings containers.
            // The Steam folder holds two saves named the same way with .sav after the number. The numbers
            // differ between the two sides: each save is named after when it was made.
            var xboxFiles = new[]
            {
                "BNS1794964737202618011857", "BNS1794964905202618012145", "BNS1794965039202618012359", "BNS1794966410202618014650",
                "BNS1794967180202618015940", "BNS1794967184202618015944", "BNS1794967185202618015945", "BNS1794967799202618020959",
                "MachineSettingsDesktop", "UserSettingsDesktop"
            }.Select(container => new XboxFile(container, container, "Data")).ToArray();
            var nonXboxFiles = new[] { "BNS1761508231202526195031.sav", "BNS1761508241202526195041.sav" };

            return new TranslationSimulator(Profile("Banishers"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("BNS1761508231202526195031")]
        [InlineData("BNS1761508241202526195041")]
        public void Banishers_SteamSave_GetsANewContainerOfItsName(string save)
        {
            Assert.Equal(Outcome.NoContainer, Banishers().ToXbox(save + ".sav").Outcome);

            string problem;
            string[] names = Profile("Banishers").Single().NewContainerNames(save + ".sav", TranslationSimulator.XboxProfileID, out problem);
            Assert.True(names != null, problem);
            Assert.Equal(new[] { save, save }, names);
        }

        [Theory]
        [InlineData("BNS1794964737202618011857")]
        [InlineData("BNS1794967799202618020959")]
        public void Banishers_XboxSave_BecomesASteamFileOfItsName(string save)
        {
            var toNonXbox = Banishers().ToNonXbox(new XboxFile(save, save, "Data"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(save + ".sav", toNonXbox.RelativePath);
        }

        [Theory]
        [InlineData("MachineSettingsDesktop")]
        [InlineData("UserSettingsDesktop")]
        public void Banishers_Settings_AreNotCovered(string container)
        {
            Assert.Equal(Outcome.NoTranslation, Banishers().ToNonXbox(new XboxFile(container, container, "Data")).Outcome);
        }

        [Fact]
        public void Banishers_DotInTheName_IsNotAnyCharacter()
        {
            Assert.Equal(Outcome.NoTranslation, Banishers().ToXbox("BNS1761508231202526195031xsav").Outcome);
        }

        #endregion

        #region STAR WARS - Knights of the Old Republic (#363)

        // Taken out of testing after #363. The reporter copied a GOG save into an Xbox slot, the files
        // highlighted and copied as the tests below expect, and the game called the slot damaged. Each Xbox
        // slot also holds .sig files that the GOG save has no counterpart for. The tests stay as the record
        // of what was checked.

        private static readonly string[] KnightsOfTheOldRepublicSlots =
        {
            "2A3645F3D757|Game 13 - 0h 1m|13", "2BC6F6C88D20|Game 4 - 10h 8m|4", "2D7903A23802|Game 2 - 8h 50m|2",
            "2DB003AB5A45|Game 3 - 9h 16m|3", "CA74A90E36B5|Game 12 - 21h 17m|12", "CBD46484291C|Game 10 - 17h 53m|10",
            "CC4986C4291C|Game 11 - 19h 10m|11", "F701AF31170F|Game 5 - 11h 31m|5", "F73FD17A170F|Game 6 - 12h 37m|6",
            "F76D262A24A8|Game 1 - 23h 56m|1", "F77BF3BB170F|Game 7 - 13h 15m|7", "F7BD15F9170F|Game 8 - 14h 40m|8",
            "F834383C170F|Game 9 - 16h 20m|9"
        };

        private static readonly string[] KnightsOfTheOldRepublicSlotFiles =
        {
            "GLOBALVARS.res", "PARTYTABLE.res", "SAVEGAME.sav", "SAVE_DATA.sig", "SAVE_HEADER.sig", "SAVE_HEADERVAR.sig",
            "SAVE_INFO.sig", "SAVE_PARTY.sig", "SAVE_VARS.sig", "Screen.sig", "Screen.tga", "savenfo.res"
        };

        private static XboxFile KnightsOfTheOldRepublicBlob(int slot, string file)
        {
            string[] container = KnightsOfTheOldRepublicSlots.Select(s => s.Split('|')).Single(s => s[2] == slot.ToString());
            return new XboxFile("U4c410003/" + container[0], container[1], slot.ToString("000000") + " - Slot" + slot + "/" + file + "00");
        }

        private static TranslationSimulator KnightsOfTheOldRepublic()
        {
            // The tables posted in #363, from v.0.4.17, so with no sizes. The Game Pass version is the console
            // game under backward compatibility. Each save is a container named U4c410003/ and an ID, with a
            // second name such as "Game 1 - 23h 56m", holding the save's files in a folder such as
            // "000001 - Slot1/" with 00 after each name, .sig files beside them, and SaveImage.XBX00 and
            // SaveMeta.xbx00. GOG keeps a folder per save, "000001 - AUTOSAVE" and "000002 - Game1": the number
            // in front is one more than on Xbox, so the saves pair by the number after Game and Slot.
            var xboxFiles = new List<XboxFile>
            {
                new XboxFile("T4c410003/opt.res", "Title Metadata", "data00"),
                new XboxFile("T4c410003/opt.sig", "Title Metadata", "data00"),
                new XboxFile("U4c410003", "Title Metadata", "SaveImage.xbx00"),
                new XboxFile("U4c410003", "Title Metadata", "TitleImage.xbx00"),
                new XboxFile("U4c410003", "Title Metadata", "TitleMeta.xbx00")
            };
            foreach (string autosaveFile in new[] { "PLAYER_INFO.sig", "REBOOT.sav", "REBOOT_DATA.sig", "REBOOT_HEADER.sig", "REBOOT_HEADERVAR.sig", "SAVEGAME.sav", "SAVE_DATA.sig", "SAVE_HEADER.sig", "SAVE_HEADERVAR.sig", "SAVE_INFO.sig", "pifo.ifo", "savenfo.res" })
            {
                xboxFiles.Add(new XboxFile("U4c410003/8DD53EC93D8B", "Auto Save", "000000 - AUTOSAVE/" + autosaveFile + "00"));
            }
            foreach (string[] slot in KnightsOfTheOldRepublicSlots.Select(s => s.Split('|')))
            {
                int number = int.Parse(slot[2]);
                xboxFiles.AddRange(KnightsOfTheOldRepublicSlotFiles.Select(f => KnightsOfTheOldRepublicBlob(number, f)));
                xboxFiles.Add(new XboxFile("U4c410003/" + slot[0], slot[1], "SaveImage.XBX00"));
                xboxFiles.Add(new XboxFile("U4c410003/" + slot[0], slot[1], "SaveMeta.xbx00"));
            }
            var nonXboxFiles = new[]
            {
                "000001 - AUTOSAVE\\GLOBALVARS.res", "000001 - AUTOSAVE\\PARTYTABLE.res", "000001 - AUTOSAVE\\pifo.ifo",
                "000001 - AUTOSAVE\\SAVEGAME.sav", "000001 - AUTOSAVE\\savenfo.res",
                "000002 - Game1\\GLOBALVARS.res", "000002 - Game1\\PARTYTABLE.res", "000002 - Game1\\SAVEGAME.sav",
                "000002 - Game1\\savenfo.res", "000002 - Game1\\Screen.tga"
            };

            return new TranslationSimulator(Profile("KnightsOfTheOldRepublic"), xboxFiles.ToArray(), nonXboxFiles);
        }

        [Theory]
        [InlineData("GLOBALVARS.res")]
        [InlineData("PARTYTABLE.res")]
        [InlineData("SAVEGAME.sav")]
        [InlineData("savenfo.res")]
        [InlineData("Screen.tga")]
        public void KnightsOfTheOldRepublic_GogGame1_ReplacesXboxGame1(string file)
        {
            var toXbox = KnightsOfTheOldRepublic().ToXbox("000002 - Game1\\" + file);

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(KnightsOfTheOldRepublicBlob(1, file).ToString(), toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("GLOBALVARS.res")]
        [InlineData("SAVEGAME.sav")]
        [InlineData("Screen.tga")]
        public void KnightsOfTheOldRepublic_XboxGame1_ReplacesGogGame1(string file)
        {
            var toNonXbox = KnightsOfTheOldRepublic().ToNonXbox(KnightsOfTheOldRepublicBlob(1, file));

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("000002 - Game1\\" + file, toNonXbox.RelativePath);
        }

        [Theory]
        [InlineData(9)]
        [InlineData(10)]
        [InlineData(13)]
        public void KnightsOfTheOldRepublic_GogFolderRenamed_ReplacesThatXboxSlot(int slot)
        {
            // A GOG save copied to a folder named for another slot, such as "000014 - Game13", goes to that slot.
            var toXbox = KnightsOfTheOldRepublic().ToXbox((slot + 1).ToString("000000") + " - Game" + slot + "\\SAVEGAME.sav");

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(KnightsOfTheOldRepublicBlob(slot, "SAVEGAME.sav").ToString(), toXbox.XboxFile.ToString());
        }

        [Fact]
        public void KnightsOfTheOldRepublic_Game1_DoesNotMatchGame10To13()
        {
            var toXbox = KnightsOfTheOldRepublic().ToXbox("000002 - Game1\\SAVEGAME.sav");

            Assert.Equal(KnightsOfTheOldRepublicBlob(1, "SAVEGAME.sav").ToString(), toXbox.XboxFile.ToString());
            Assert.Equal(Outcome.ExistingFile, KnightsOfTheOldRepublic().ToXbox("000011 - Game10\\SAVEGAME.sav").Outcome);
        }

        [Theory]
        [InlineData("SAVE_DATA.sig")]
        [InlineData("Screen.sig")]
        public void KnightsOfTheOldRepublic_XboxSignatures_AreNotCovered(string file)
        {
            Assert.Equal(Outcome.NoTranslation, KnightsOfTheOldRepublic().ToNonXbox(KnightsOfTheOldRepublicBlob(1, file)).Outcome);
        }

        [Fact]
        public void KnightsOfTheOldRepublic_SaveImageAndMeta_AreNotCovered()
        {
            Assert.Equal(Outcome.NoTranslation, KnightsOfTheOldRepublic().ToNonXbox(new XboxFile("U4c410003/F76D262A24A8", "Game 1 - 23h 56m", "SaveMeta.xbx00")).Outcome);
        }

        [Theory]
        [InlineData("000001 - AUTOSAVE\\SAVEGAME.sav")]
        [InlineData("000001 - AUTOSAVE\\pifo.ifo")]
        public void KnightsOfTheOldRepublic_Autosave_IsNotCovered(string path)
        {
            // The two autosaves hold different files (Xbox has REBOOT.sav and no GLOBALVARS.res), so it is left out.
            Assert.Equal(Outcome.NoTranslation, KnightsOfTheOldRepublic().ToXbox(path).Outcome);
        }

        #endregion

        #region Kingdom Come: Deliverance II (#280, #366)

        private static XboxFile KingdomComeBlob(string file)
        {
            return new XboxFile("saves/playline0", "", file);
        }

        private static TranslationSimulator KingdomComeDeliveranceII()
        {
            var xboxFiles = new[] { "autosave385.whs", "autosave386.whs", "autosave388.whs", "exit.whs", "permanent338.whs", "permanent346.whs", "permanent371.whs", "save378.whs", "save379.whs", "save387.whs" }
                .Select(KingdomComeBlob)
                .Concat(new[]
                {
                    new XboxFile("Profiles", "", "settings.xml"),
                    new XboxFile("Profiles/DestinedLemur0", "", "profile.xml")
                })
                .ToArray();
            var nonXboxFiles = new[] { "steam_autocloud.vdf", "playline0\\autosave003.whs", "playline0\\exit.whs", "playline0\\permanent001.whs", "playline0\\permanent002.whs" };
            return new TranslationSimulator(Profile("KingdomComeDeliveranceII"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("autosave385.whs")]
        [InlineData("permanent371.whs")]
        [InlineData("save387.whs")]
        public void KingdomCome_XboxSave_GoesToSteamPlayline(string file)
        {
            var toNonXbox = KingdomComeDeliveranceII().ToNonXbox(KingdomComeBlob(file));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal("playline0\\" + file, toNonXbox.RelativePath);
        }

        [Fact]
        public void KingdomCome_XboxExit_ReplacesSteamExit()
        {
            var toNonXbox = KingdomComeDeliveranceII().ToNonXbox(KingdomComeBlob("exit.whs"));

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("playline0\\exit.whs", toNonXbox.RelativePath);
        }

        [Theory]
        [InlineData("autosave003.whs")]
        [InlineData("permanent001.whs")]
        public void KingdomCome_SteamSave_GoesToXboxPlayline(string file)
        {
            var toXbox = KingdomComeDeliveranceII().ToXbox("playline0\\" + file);

            Assert.Equal(Outcome.NewFile, toXbox.Outcome);
            Assert.Equal("saves/playline0", toXbox.XboxFile.ContainerName1);
            Assert.Equal("", toXbox.XboxFile.ContainerName2);
            Assert.Equal(file, toXbox.NewFileID);
        }

        [Fact]
        public void KingdomCome_SteamExit_ReplacesXboxExit()
        {
            var toXbox = KingdomComeDeliveranceII().ToXbox("playline0\\exit.whs");

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(KingdomComeBlob("exit.whs").ToString(), toXbox.XboxFile.ToString());
        }

        [Fact]
        public void KingdomCome_ProfilesAndSteamCloud_AreNotCovered()
        {
            TranslationSimulator game = KingdomComeDeliveranceII();

            Assert.Equal(Outcome.NoTranslation, game.ToNonXbox(new XboxFile("Profiles", "", "settings.xml")).Outcome);
            Assert.Equal(Outcome.NoTranslation, game.ToNonXbox(new XboxFile("Profiles/DestinedLemur0", "", "profile.xml")).Outcome);
            Assert.Equal(Outcome.NoTranslation, game.ToXbox("steam_autocloud.vdf").Outcome);
        }

        #endregion

        #region Totally Reliable Delivery Service (#370)

        // Taken out of testing after #370. The reporter copied progress.dad from Steam to the Xbox blob these
        // tests expect, and the Game Pass version reset their progress in place of loading it. The tests stay
        // as the record of what was checked.

        // The profile folder whose decimal form, 2533274922204428, starts the posted Xbox blob names.
        private const string DeliveryServiceProfile = "0009000007DB3D0C";

        private static TranslationSimulator TotallyReliableDeliveryService()
        {
            var xboxFiles = new[]
            {
                new XboxFile("Saves", "Saves", "2533274922204428prefs.trd"),
                new XboxFile("Saves", "Saves", "2533274922204428progress.trd"),
                new XboxFile("TotallyReliableDeliveryService", "TotallyReliableDeliveryService", "saveGame")
            };
            // Posted from the folder above the save folder, so every path started with
            // "Totally Reliable Delivery Service\". Here they are relative to that inner folder,
            // the one the reporter is told to pick, which also holds Unity's folder as a Unity
            // game's save folder does.
            var nonXboxFiles = new[]
            {
                "150902304432410300.png", "bpl.ist", "outfits0.dad", "progress.dad",
                "Unity\\9cd2f0b6-3d2a-4aac-8ee5-74a47e39e254\\Analytics\\config",
                "Unity\\9cd2f0b6-3d2a-4aac-8ee5-74a47e39e254\\Analytics\\values",
                "Unity\\local.2524f3b5886a93b45a1829e290f066d6\\Analytics\\config"
            };
            return new TranslationSimulator(Profile("TotallyReliableDeliveryService"), xboxFiles, nonXboxFiles, DeliveryServiceProfile);
        }

        [Fact]
        public void TotallyReliableDeliveryService_Progress_MapsBothWays()
        {
            TranslationSimulator game = TotallyReliableDeliveryService();

            var toXbox = game.ToXbox("progress.dad");
            var toNonXbox = game.ToNonXbox(new XboxFile("Saves", "Saves", "2533274922204428progress.trd"));

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("2533274922204428progress.trd", toXbox.XboxFile.FileID);
            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("progress.dad", toNonXbox.RelativePath);
        }

        [Fact]
        public void TotallyReliableDeliveryService_AnotherProfilesProgress_IsNotCovered()
        {
            Assert.Equal(Outcome.NoTranslation, TotallyReliableDeliveryService().ToNonXbox(new XboxFile("Saves", "Saves", "2533274922204429progress.trd")).Outcome);
        }

        [Theory]
        [InlineData("outfits0.dad")]
        [InlineData("bpl.ist")]
        [InlineData("150902304432410300.png")]
        [InlineData("Unity\\local.2524f3b5886a93b45a1829e290f066d6\\Analytics\\config")]
        public void TotallyReliableDeliveryService_OtherSteamFiles_AreNotSentToXbox(string file)
        {
            Assert.Equal(Outcome.NoTranslation, TotallyReliableDeliveryService().ToXbox(file).Outcome);
        }

        [Theory]
        [InlineData("Saves", "2533274922204428prefs.trd")]
        [InlineData("TotallyReliableDeliveryService", "saveGame")]
        public void TotallyReliableDeliveryService_OtherXboxFiles_AreNotCovered(string container, string blob)
        {
            Assert.Equal(Outcome.NoTranslation, TotallyReliableDeliveryService().ToNonXbox(new XboxFile(container, container, blob)).Outcome);
        }

        #endregion

        #region The Outer Worlds 2 (#377)

        // Each Game Pass save is a container named by the save's ID, with "TOW Save Game" as its second
        // name, holding Metadata.dat, SaveGameScreenshot.png and SavedState.dat. Steam keeps a folder of
        // the same name holding Metadata.dat, SaveGameScreenshot.png and SaveGame.dat. Every container
        // posted has a folder of its name on Steam, though most of those folders hold only the picture.
        private static readonly string[] OuterWorlds2Containers =
        {
            "035FEE2D4670F883BFA9AC8B02C0336C", "0414D05C499686BBEC2A1A90D82019E6", "0CA536C94CE9A283F53439A8FA03C451",
            "0E4107814561334592832EB8B5D462C4", "1265B1A64ADCAF6D65F40B98FF845617", "132EEA384EAF01C6DE4FF39E34B0ADA4",
            "1424E2CC49249F106F06DF81D3CF4D59", "16A5DF4C4F5AFA58AF64DFBCCEC921EC", "1FDB7A2941B58C3493CD1D9D0EDACA4D",
            "2919C186450CDD1DD6912C9327BD6DD2", "2BE3702F47D44B9216AA33ADCF908761", "37A80510436D9854157C62A8AC437997",
            "38A5321B442619EFE8B8CFAAEA633DDF", "3EE1A9594800BFE7D8C9758767A88433", "40231FB64BBC5E7887F81E94A550C071",
            "416FDDC54FF86DF96D8D97AD50BB2167", "424255DD403E4D83196B079561A69204", "48FB9C644667D9AB8BC1C7B75A0B882E",
            "4EF7BC6F478869FCF497F99C89D5140F", "537A7B4143D74E595BFE6E94A18C5FAA", "54C886F94A4131E69FB3639B0566633C",
            "581258B54C68D3A205F51CBC34DCD09F", "5CBC91C54847F2742D57CDAC5EDB762B", "66EF0F4C4E1C0748CB6101B49011194C",
            "6B414DDB48C33214E2066795983D1A2E", "6BCA25874C9335B6CF4B8EA0E0249FEA", "746D374C475D1E156E4B8FA1CBB11874",
            "77A77C67438D1FA8D7475FB2167A4183", "7A6B0C6C491137E238B929AC74964894", "810E1B834082B1179DF885800027C001",
            "83A850694C0309E05AE8879248A3E2F8", "86A1F5B64BD69C8593B0A5B6798F2B74", "86AD184E4B0EE2763997C59A18935447",
            "8B06B2D14701BCE5AF69B69CD1F85849", "930320484DE31853A653A9BC965B188E", "973843ED4A0AE947FAC18B83302B0721",
            "9F8AC795499BB3E65A3E6EA06F403EAE", "A7576F9C436E47528BF955B954C1EC70", "Autosave00",
            "Autosave01", "Autosave02", "B3825E374FD4A626B02F23A6046D8903",
            "B6B94899427E1A8A60C673A553ACD471", "C119A863456E9F29BAA769A0ED2B698F", "C1F69A534974E3979324D1B745252646",
            "C300C08244FF9B1DDBA93E9B4D0DA2A5", "C398C64B4CD9A2E4B09DB682E7C44F09", "C7165789498FDFB06EAD62BDBA356A3B",
            "CC32E9F84009917AD03B6FB5884C7F49", "D54792EC4F7608D6DC45FF9C0E5DF371", "D77EC53A4682BEBDC0D20093DAEDD2B1",
            "D8272F204DB639585172B98114CCF7BA", "F07B843840ED4C6FFB2D14A627A57204", "F69A3BB746ECF12497985A91F99F4155",
            "F996EFB045F5A87AD895F68B7205E453", "FA3B25664FD6BD11A8D3549C43745DE7"
        };

        private static TranslationSimulator OuterWorlds2()
        {
            var xboxFiles = OuterWorlds2Containers
                .SelectMany(save => new[] { "Metadata.dat", "SaveGameScreenshot.png", "SavedState.dat" }.Select(blob => new XboxFile(save, "TOW Save Game", blob)))
                .Concat(new[] { new XboxFile("UserContainer", "User Settings Data", "UserSettings_WinGDK.dat") })
                .ToArray();
            var nonXboxFiles = new[]
            {
                "steam_autocloud.vdf", "035FEE2D4670F883BFA9AC8B02C0336C\\SaveGameScreenshot.png",
                "0414D05C499686BBEC2A1A90D82019E6\\SaveGameScreenshot.png", "0CA536C94CE9A283F53439A8FA03C451\\SaveGameScreenshot.png",
                "0E4107814561334592832EB8B5D462C4\\SaveGameScreenshot.png", "1265B1A64ADCAF6D65F40B98FF845617\\SaveGameScreenshot.png",
                "132EEA384EAF01C6DE4FF39E34B0ADA4\\SaveGameScreenshot.png", "1424E2CC49249F106F06DF81D3CF4D59\\SaveGameScreenshot.png",
                "16A5DF4C4F5AFA58AF64DFBCCEC921EC\\SaveGameScreenshot.png", "1FDB7A2941B58C3493CD1D9D0EDACA4D\\SaveGameScreenshot.png",
                "2919C186450CDD1DD6912C9327BD6DD2\\SaveGameScreenshot.png", "2BE3702F47D44B9216AA33ADCF908761\\SaveGameScreenshot.png",
                "37A80510436D9854157C62A8AC437997\\SaveGameScreenshot.png", "38A5321B442619EFE8B8CFAAEA633DDF\\SaveGameScreenshot.png",
                "3EE1A9594800BFE7D8C9758767A88433\\SaveGameScreenshot.png", "40231FB64BBC5E7887F81E94A550C071\\SaveGameScreenshot.png",
                "416FDDC54FF86DF96D8D97AD50BB2167\\SaveGameScreenshot.png", "424255DD403E4D83196B079561A69204\\SaveGameScreenshot.png",
                "48FB9C644667D9AB8BC1C7B75A0B882E\\SaveGameScreenshot.png", "4EF7BC6F478869FCF497F99C89D5140F\\SaveGameScreenshot.png",
                "537A7B4143D74E595BFE6E94A18C5FAA\\SaveGameScreenshot.png", "54C886F94A4131E69FB3639B0566633C\\SaveGameScreenshot.png",
                "581258B54C68D3A205F51CBC34DCD09F\\SaveGameScreenshot.png", "5CBC91C54847F2742D57CDAC5EDB762B\\SaveGameScreenshot.png",
                "66EF0F4C4E1C0748CB6101B49011194C\\SaveGameScreenshot.png", "6B414DDB48C33214E2066795983D1A2E\\SaveGameScreenshot.png",
                "6BCA25874C9335B6CF4B8EA0E0249FEA\\SaveGameScreenshot.png", "746D374C475D1E156E4B8FA1CBB11874\\SaveGameScreenshot.png",
                "77A77C67438D1FA8D7475FB2167A4183\\SaveGameScreenshot.png", "7A6B0C6C491137E238B929AC74964894\\SaveGameScreenshot.png",
                "810E1B834082B1179DF885800027C001\\SaveGameScreenshot.png", "83A850694C0309E05AE8879248A3E2F8\\SaveGameScreenshot.png",
                "86A1F5B64BD69C8593B0A5B6798F2B74\\SaveGameScreenshot.png", "86AD184E4B0EE2763997C59A18935447\\SaveGameScreenshot.png",
                "8B06B2D14701BCE5AF69B69CD1F85849\\SaveGameScreenshot.png", "930320484DE31853A653A9BC965B188E\\SaveGameScreenshot.png",
                "973843ED4A0AE947FAC18B83302B0721\\SaveGameScreenshot.png", "9F8AC795499BB3E65A3E6EA06F403EAE\\SaveGameScreenshot.png",
                "A7576F9C436E47528BF955B954C1EC70\\SaveGameScreenshot.png", "Autosave00\\Metadata.dat",
                "Autosave00\\SaveGame.dat", "Autosave00\\SaveGameScreenshot.png",
                "Autosave01\\SaveGameScreenshot.png", "Autosave02\\SaveGameScreenshot.png",
                "B3825E374FD4A626B02F23A6046D8903\\SaveGameScreenshot.png", "B6B94899427E1A8A60C673A553ACD471\\SaveGameScreenshot.png",
                "C119A863456E9F29BAA769A0ED2B698F\\SaveGameScreenshot.png", "C1F69A534974E3979324D1B745252646\\SaveGameScreenshot.png",
                "C300C08244FF9B1DDBA93E9B4D0DA2A5\\SaveGameScreenshot.png", "C398C64B4CD9A2E4B09DB682E7C44F09\\SaveGameScreenshot.png",
                "C62E9ED848880DF9F740AF8B962AE428\\Metadata.dat", "C62E9ED848880DF9F740AF8B962AE428\\SaveGame.dat",
                "C62E9ED848880DF9F740AF8B962AE428\\SaveGameScreenshot.png", "C7165789498FDFB06EAD62BDBA356A3B\\SaveGameScreenshot.png",
                "CC32E9F84009917AD03B6FB5884C7F49\\SaveGameScreenshot.png", "D54792EC4F7608D6DC45FF9C0E5DF371\\SaveGameScreenshot.png",
                "D77EC53A4682BEBDC0D20093DAEDD2B1\\SaveGameScreenshot.png", "D8272F204DB639585172B98114CCF7BA\\SaveGameScreenshot.png",
                "F07B843840ED4C6FFB2D14A627A57204\\SaveGameScreenshot.png", "F69A3BB746ECF12497985A91F99F4155\\SaveGameScreenshot.png",
                "F996EFB045F5A87AD895F68B7205E453\\SaveGameScreenshot.png", "FA3B25664FD6BD11A8D3549C43745DE7\\SaveGameScreenshot.png"
            };
            return new TranslationSimulator(Profile("TheOuterWorlds2"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("Autosave00", "SavedState.dat", "Autosave00\\SaveGame.dat")]
        [InlineData("Autosave00", "Metadata.dat", "Autosave00\\Metadata.dat")]
        [InlineData("Autosave00", "SaveGameScreenshot.png", "Autosave00\\SaveGameScreenshot.png")]
        [InlineData("035FEE2D4670F883BFA9AC8B02C0336C", "SaveGameScreenshot.png", "035FEE2D4670F883BFA9AC8B02C0336C\\SaveGameScreenshot.png")]
        public void OuterWorlds2_XboxSave_ReplacesSteamFileOfItsName(string container, string blob, string path)
        {
            var toNonXbox = OuterWorlds2().ToNonXbox(new XboxFile(container, "TOW Save Game", blob));

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.PathOnDisk);
        }

        [Theory]
        [InlineData("Autosave01", "SavedState.dat", "Autosave01\\SaveGame.dat")]
        [InlineData("035FEE2D4670F883BFA9AC8B02C0336C", "SavedState.dat", "035FEE2D4670F883BFA9AC8B02C0336C\\SaveGame.dat")]
        [InlineData("035FEE2D4670F883BFA9AC8B02C0336C", "Metadata.dat", "035FEE2D4670F883BFA9AC8B02C0336C\\Metadata.dat")]
        public void OuterWorlds2_XboxSave_GoesToSteamFolderOfItsName(string container, string blob, string path)
        {
            var toNonXbox = OuterWorlds2().ToNonXbox(new XboxFile(container, "TOW Save Game", blob));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.PathOnDisk);
        }

        [Theory]
        [InlineData("Autosave00\\SaveGame.dat", "SavedState.dat")]
        [InlineData("Autosave00\\Metadata.dat", "Metadata.dat")]
        [InlineData("Autosave00\\SaveGameScreenshot.png", "SaveGameScreenshot.png")]
        [InlineData("FA3B25664FD6BD11A8D3549C43745DE7\\SaveGameScreenshot.png", "SaveGameScreenshot.png")]
        public void OuterWorlds2_SteamSave_ReplacesXboxBlob(string path, string blob)
        {
            var toXbox = OuterWorlds2().ToXbox(path);

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(path.Substring(0, path.IndexOf('\\')), toXbox.XboxFile.ContainerName1);
            Assert.Equal("TOW Save Game", toXbox.XboxFile.ContainerName2);
            Assert.Equal(blob, toXbox.XboxFile.FileID);
        }

        [Fact]
        public void OuterWorlds2_SteamOnlySave_HasNoXboxContainerYet()
        {
            Assert.Equal(Outcome.NoContainer, OuterWorlds2().ToXbox("C62E9ED848880DF9F740AF8B962AE428\\SaveGame.dat").Outcome);
        }

        [Fact]
        public void OuterWorlds2_SettingsAndSteamCloud_AreNotCovered()
        {
            TranslationSimulator game = OuterWorlds2();

            Assert.Equal(Outcome.NoTranslation, game.ToNonXbox(new XboxFile("UserContainer", "User Settings Data", "UserSettings_WinGDK.dat")).Outcome);
            Assert.Equal(Outcome.NoTranslation, game.ToXbox("steam_autocloud.vdf").Outcome);
        }

        #endregion

        #region DOOM: The Dark Ages (#379)

        // Each Game Pass save is a container whose two names are the name of a folder in the Steam save
        // folder, holding a blob for each file in that folder. The Game Pass version also keeps a
        // .checksum blob beside game_duration.dat and its backup, which the Steam folder has no file for,
        // so those are left out.
        private static TranslationSimulator DoomTheDarkAges()
        {
            // The tables as posted in #379, from v.0.4.17.
            var xboxFiles = new[]
            {
                new XboxFile("GAME-AUTOSAVE1", "GAME-AUTOSAVE1", "game.details"),
                new XboxFile("GAME-AUTOSAVE1", "GAME-AUTOSAVE1", "game.details-BACKUP"),
                new XboxFile("GAME-AUTOSAVE1", "GAME-AUTOSAVE1", "game_duration.dat"),
                new XboxFile("GAME-AUTOSAVE1", "GAME-AUTOSAVE1", "game_duration.dat-BACKUP"),
                new XboxFile("GAME-AUTOSAVE1", "GAME-AUTOSAVE1", "game_duration.dat-BACKUP.checksum"),
                new XboxFile("GAME-AUTOSAVE1", "GAME-AUTOSAVE1", "game_duration.dat.checksum"),
                new XboxFile("PROFILE", "PROFILE", "profile.bin")
            };
            var nonXboxFiles = new[]
            {
                "GAME-AUTOSAVE1\\game.details", "GAME-AUTOSAVE1\\game.details-BACKUP", "GAME-AUTOSAVE1\\game_duration.dat",
                "GAME-AUTOSAVE1\\game_duration.dat-BACKUP", "PROFILE\\profile.bin"
            };
            return new TranslationSimulator(Profile("DoomTheDarkAges"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("GAME-AUTOSAVE1", "game.details", "GAME-AUTOSAVE1\\game.details")]
        [InlineData("GAME-AUTOSAVE1", "game.details-BACKUP", "GAME-AUTOSAVE1\\game.details-BACKUP")]
        [InlineData("GAME-AUTOSAVE1", "game_duration.dat", "GAME-AUTOSAVE1\\game_duration.dat")]
        [InlineData("GAME-AUTOSAVE1", "game_duration.dat-BACKUP", "GAME-AUTOSAVE1\\game_duration.dat-BACKUP")]
        [InlineData("PROFILE", "profile.bin", "PROFILE\\profile.bin")]
        public void DoomTheDarkAges_XboxFile_ReplacesSteamFileOfItsName(string container, string blob, string path)
        {
            var toNonXbox = DoomTheDarkAges().ToNonXbox(new XboxFile(container, container, blob));

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.PathOnDisk);
        }

        [Theory]
        [InlineData("GAME-AUTOSAVE1\\game.details", "GAME-AUTOSAVE1", "game.details")]
        [InlineData("GAME-AUTOSAVE1\\game_duration.dat", "GAME-AUTOSAVE1", "game_duration.dat")]
        [InlineData("GAME-AUTOSAVE1\\game_duration.dat-BACKUP", "GAME-AUTOSAVE1", "game_duration.dat-BACKUP")]
        [InlineData("PROFILE\\profile.bin", "PROFILE", "profile.bin")]
        public void DoomTheDarkAges_SteamFile_ReplacesXboxBlob(string path, string container, string blob)
        {
            var toXbox = DoomTheDarkAges().ToXbox(path);

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(container, toXbox.XboxFile.ContainerName1);
            Assert.Equal(container, toXbox.XboxFile.ContainerName2);
            Assert.Equal(blob, toXbox.XboxFile.FileID);
        }

        [Theory]
        [InlineData("game_duration.dat.checksum")]
        [InlineData("game_duration.dat-BACKUP.checksum")]
        public void DoomTheDarkAges_Checksums_AreNotCovered(string blob)
        {
            Assert.Equal(Outcome.NoTranslation, DoomTheDarkAges().ToNonXbox(new XboxFile("GAME-AUTOSAVE1", "GAME-AUTOSAVE1", blob)).Outcome);
        }

        [Fact]
        public void DoomTheDarkAges_OtherSlot_GoesToSteamFolderOfItsName()
        {
            var toNonXbox = DoomTheDarkAges().ToNonXbox(new XboxFile("GAME-AUTOSAVE2", "GAME-AUTOSAVE2", "game_duration.dat"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal("GAME-AUTOSAVE2\\game_duration.dat", toNonXbox.PathOnDisk);
        }

        [Fact]
        public void DoomTheDarkAges_SteamOnlySlot_HasNoXboxContainerYet()
        {
            Assert.Equal(Outcome.NoContainer, DoomTheDarkAges().ToXbox("GAME-AUTOSAVE2\\game_duration.dat").Outcome);
        }

        #endregion

        #region Shadow of the Tomb Raider (#382)

        // Each Game Pass save is a container whose two names are the same, holding one data_98 blob.
        // The Epic version keeps save1.dat and profile.dat, which pair with GameSlot1 and Profile.
        // LastAutosave, LastBackup and LastCampsite have no file on the Epic side in the tables, and
        // save202.dat has no container, so none of those is covered until someone shows where they go.
        private static TranslationSimulator ShadowOfTheTombRaider()
        {
            // The tables as posted in #382, from v.0.4.17.
            var xboxFiles = new[]
            {
                new XboxFile("GameSlot1", "GameSlot1", "data_98"),
                new XboxFile("GameSlot2", "GameSlot2", "data_98"),
                new XboxFile("LastAutosave", "LastAutosave", "data_98"),
                new XboxFile("LastBackup", "LastBackup", "data_98"),
                new XboxFile("LastCampsite", "LastCampsite", "data_98"),
                new XboxFile("Profile", "Profile", "data_98")
            };
            var nonXboxFiles = new[] { "profile.dat", "save1.dat", "save202.dat" };
            return new TranslationSimulator(Profile("ShadowOfTheTombRaider"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("GameSlot1", "save1.dat")]
        [InlineData("Profile", "profile.dat")]
        public void ShadowOfTheTombRaider_XboxFile_ReplacesEpicFile(string container, string path)
        {
            var toNonXbox = ShadowOfTheTombRaider().ToNonXbox(new XboxFile(container, container, "data_98"));

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.PathOnDisk);
        }

        [Fact]
        public void ShadowOfTheTombRaider_SecondSlot_BecomesANewEpicFile()
        {
            var toNonXbox = ShadowOfTheTombRaider().ToNonXbox(new XboxFile("GameSlot2", "GameSlot2", "data_98"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal("save2.dat", toNonXbox.PathOnDisk);
        }

        [Theory]
        [InlineData("save1.dat", "GameSlot1")]
        [InlineData("profile.dat", "Profile")]
        public void ShadowOfTheTombRaider_EpicFile_ReplacesXboxBlob(string path, string container)
        {
            var toXbox = ShadowOfTheTombRaider().ToXbox(path);

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(container, toXbox.XboxFile.ContainerName1);
            Assert.Equal(container, toXbox.XboxFile.ContainerName2);
            Assert.Equal("data_98", toXbox.XboxFile.FileID);
        }

        [Theory]
        [InlineData("LastAutosave")]
        [InlineData("LastBackup")]
        [InlineData("LastCampsite")]
        public void ShadowOfTheTombRaider_OtherContainers_AreNotCovered(string container)
        {
            Assert.Equal(Outcome.NoTranslation, ShadowOfTheTombRaider().ToNonXbox(new XboxFile(container, container, "data_98")).Outcome);
        }

        [Fact]
        public void ShadowOfTheTombRaider_Save202_IsNotCovered()
        {
            Assert.Equal(Outcome.NoTranslation, ShadowOfTheTombRaider().ToXbox("save202.dat").Outcome);
        }

        #endregion

        #region John Carpenter's Toxic Commando (#384)

        // The Game Pass version keeps the save in one container, MainConfig, with a blob for each file
        // under cfg\. The Steam version keeps the same files loose in its config folder, each with a
        // .backup beside it. Only the progress files both sides have are covered: user_settings.cfg is
        // settings, and the Steam-only files (achievements.cfg, the progression caches, tutorial.cfg and
        // others) have no blob on the Game Pass side to replace.
        private static TranslationSimulator ToxicCommando()
        {
            // The tables as posted in #384, from v.0.4.17.
            string[] blobs =
            {
                "achievements_common.cfg", "activityCards.cfg", "user_profile.cfg", "user_progression.cfg",
                "user_progression_contracts_episodes_walkthrough.cfg", "user_progression_pve_character_progression.cfg",
                "user_progression_pve_consumables_progression.cfg", "user_progression_pve_episodes_walkthrough.cfg",
                "user_progression_pve_firearms_progression.cfg", "user_progression_pve_melees_progression.cfg",
                "user_progression_pve_perks_progression.cfg", "user_progression_pve_profile_customization_progression.cfg",
                "user_progression_pve_vehicle_progression.cfg", "user_settings.cfg"
            };
            var xboxFiles = blobs.Select(b => new XboxFile("MainConfig", "MainConfig", "cfg\\" + b)).ToArray();
            string[] steamFiles =
            {
                "achievements.cfg", "achievements_common.cfg", "activityCards.cfg", "bi_progression.cfg", "pros.cfg",
                "tutorial.cfg", "user_profile.cfg", "user_progression.cfg", "user_progression_cache.cfg",
                "user_progression_cache_enemies.cfg", "user_progression_cache_others.cfg",
                "user_progression_cache_received_dmg.cfg", "user_progression_cache_usages.cfg",
                "user_progression_pve_character_progression.cfg", "user_progression_pve_consumables_progression.cfg",
                "user_progression_pve_episodes_walkthrough.cfg", "user_progression_pve_firearms_progression.cfg",
                "user_progression_pve_melees_progression.cfg", "user_progression_pve_perks_progression.cfg",
                "user_progression_pve_profile_customization_progression.cfg", "user_progression_pve_vehicle_progression.cfg",
                "user_settings.cfg"
            };
            var nonXboxFiles = steamFiles.Concat(steamFiles.Select(f => f + ".backup")).Concat(new[] { "steam_autocloud.vdf" }).ToArray();
            return new TranslationSimulator(Profile("ToxicCommando"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("achievements_common.cfg")]
        [InlineData("activityCards.cfg")]
        [InlineData("user_profile.cfg")]
        [InlineData("user_progression.cfg")]
        [InlineData("user_progression_pve_character_progression.cfg")]
        [InlineData("user_progression_pve_consumables_progression.cfg")]
        [InlineData("user_progression_pve_episodes_walkthrough.cfg")]
        [InlineData("user_progression_pve_firearms_progression.cfg")]
        [InlineData("user_progression_pve_melees_progression.cfg")]
        [InlineData("user_progression_pve_perks_progression.cfg")]
        [InlineData("user_progression_pve_profile_customization_progression.cfg")]
        [InlineData("user_progression_pve_vehicle_progression.cfg")]
        public void ToxicCommando_SteamFile_ReplacesXboxBlob(string path)
        {
            var toXbox = ToxicCommando().ToXbox(path);

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("MainConfig", toXbox.XboxFile.ContainerName1);
            Assert.Equal("MainConfig", toXbox.XboxFile.ContainerName2);
            Assert.Equal("cfg\\" + path, toXbox.XboxFile.FileID);
        }

        [Theory]
        [InlineData("achievements_common.cfg")]
        [InlineData("user_profile.cfg")]
        [InlineData("user_progression.cfg")]
        [InlineData("user_progression_pve_vehicle_progression.cfg")]
        public void ToxicCommando_XboxFile_ReplacesSteamFile(string path)
        {
            var toNonXbox = ToxicCommando().ToNonXbox(new XboxFile("MainConfig", "MainConfig", "cfg\\" + path));

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.PathOnDisk);
        }

        [Fact]
        public void ToxicCommando_XboxOnlyContracts_BecomesANewSteamFile()
        {
            var toNonXbox = ToxicCommando().ToNonXbox(new XboxFile("MainConfig", "MainConfig", "cfg\\user_progression_contracts_episodes_walkthrough.cfg"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal("user_progression_contracts_episodes_walkthrough.cfg", toNonXbox.PathOnDisk);
        }

        [Theory]
        [InlineData("user_settings.cfg")]
        [InlineData("user_profile.cfg.backup")]
        [InlineData("achievements.cfg")]
        [InlineData("bi_progression.cfg")]
        [InlineData("pros.cfg")]
        [InlineData("tutorial.cfg")]
        [InlineData("user_progression_cache.cfg")]
        [InlineData("user_progression_cache_enemies.cfg")]
        [InlineData("steam_autocloud.vdf")]
        public void ToxicCommando_SettingsBackupsAndSteamOnlyFiles_AreNotCovered(string path)
        {
            Assert.Equal(Outcome.NoTranslation, ToxicCommando().ToXbox(path).Outcome);
        }

        [Fact]
        public void ToxicCommando_XboxSettings_AreNotCovered()
        {
            Assert.Equal(Outcome.NoTranslation, ToxicCommando().ToNonXbox(new XboxFile("MainConfig", "MainConfig", "cfg\\user_settings.cfg")).Outcome);
        }

        #endregion

        #region SILENT HILL f (#386)

        // Each Game Pass save is a container whose two names are the name of a .sav file in the other
        // version's save folder, holding one Data blob. SaveSlotSystem goes the same way as the slots.
        private static TranslationSimulator SilentHillF()
        {
            // The tables as posted in #386, from v.0.4.17.
            var xboxFiles = new[] { "1", "100", "4", "System" }
                .Select(s => new XboxFile("SaveSlot" + s, "SaveSlot" + s, "Data")).ToArray();
            var nonXboxFiles = new[]
            {
                "SaveSlot1.sav", "SaveSlot100.sav", "SaveSlot101.sav", "SaveSlot102.sav", "SaveSlot2.sav",
                "SaveSlot3.sav", "SaveSlot4.sav", "SaveSlotSystem.sav"
            };
            return new TranslationSimulator(Profile("SilentHillF"), xboxFiles, nonXboxFiles);
        }

        [Theory]
        [InlineData("1")]
        [InlineData("4")]
        [InlineData("100")]
        [InlineData("System")]
        public void SilentHillF_PCSave_ReplacesXboxData(string slot)
        {
            var toXbox = SilentHillF().ToXbox("SaveSlot" + slot + ".sav");

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("SaveSlot" + slot, toXbox.XboxFile.ContainerName1);
            Assert.Equal("SaveSlot" + slot, toXbox.XboxFile.ContainerName2);
            Assert.Equal("Data", toXbox.XboxFile.FileID);
        }

        [Theory]
        [InlineData("1")]
        [InlineData("4")]
        [InlineData("100")]
        [InlineData("System")]
        public void SilentHillF_XboxSave_ReplacesPCFile(string slot)
        {
            var toNonXbox = SilentHillF().ToNonXbox(new XboxFile("SaveSlot" + slot, "SaveSlot" + slot, "Data"));

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("SaveSlot" + slot + ".sav", toNonXbox.PathOnDisk);
        }

        [Theory]
        [InlineData("SaveSlot2.sav")]
        [InlineData("SaveSlot3.sav")]
        [InlineData("SaveSlot101.sav")]
        [InlineData("SaveSlot102.sav")]
        public void SilentHillF_PCOnlySlot_HasNoXboxContainerYet(string path)
        {
            Assert.Equal(Outcome.NoContainer, SilentHillF().ToXbox(path).Outcome);
        }

        [Fact]
        public void SilentHillF_OtherXboxBlob_IsNotCovered()
        {
            Assert.Equal(Outcome.NoTranslation, SilentHillF().ToNonXbox(new XboxFile("SaveSlot1", "SaveSlot1", "Other")).Outcome);
        }

        #endregion

        #region Hollow Knight: Silksong (#391)

        // Each Game Pass slot N is a container saveN holding the blob userN.dat, the name of the other
        // version's file. The other version keeps its files in a numbered folder per user, which the
        // translation leaves to the save location (<user-id>). restoreN holds restore points and an
        // older version's copy of the save, and sharedData holds sharedData.dat; none is covered yet.
        private static readonly XboxFile[] SilksongXboxFiles =
        {
            // The Xbox table as posted in #391, from v.0.4.17.
            new XboxFile("restore4", "restore4", "NODELrestoreData1.dat"),
            new XboxFile("restore4", "restore4", "user4_1.0.30000.dat"),
            new XboxFile("save4", "save4", "user4.dat"),
            new XboxFile("sharedData", "sharedData", "sharedData.dat")
        };

        // The non-Xbox table as posted, with "6144\" in front of every save file because the save
        // location shown was the folder above the user's own.
        private static readonly string[] SilksongPostedFiles = new[] { "AppConfig.ini", "Player-prev.log", "Player.log" }
            .Concat(SilksongUserFolderFiles().Select(f => "6144\\" + f)).ToArray();

        private static string[] SilksongUserFolderFiles()
        {
            var files = new List<string> { "shared.dat", "user1.dat", "user1.dat.bak1", "user1_1.0.28650.dat" };
            files.AddRange(new[] { 1, 12, 25 }.Select(n => "Restore_Points1\\NODELrestoreData" + n + ".dat"));
            files.AddRange(Enumerable.Range(16, 21).Where(n => n != 25).Select(n => "Restore_Points1\\restoreData" + n + ".dat"));
            return files.ToArray();
        }

        /// <summary>The same files, listed from the user's own folder, as the entry's save location gives them.</summary>
        private static TranslationSimulator Silksong()
        {
            return new TranslationSimulator(Profile("HollowKnightSilksong"), SilksongXboxFiles, SilksongUserFolderFiles());
        }

        [Fact]
        public void Silksong_PostedTable_HasTwentySevenFilesInTheUserFolder()
        {
            Assert.Equal(27, SilksongUserFolderFiles().Length);
            Assert.Equal(30, SilksongPostedFiles.Length);
        }

        [Fact]
        public void Silksong_PCSlot1_NeedsANewXboxContainer()
        {
            // The posted Xbox save has slot 4 only, so the tool asks to create save1 for the PC's slot 1.
            Assert.Equal(Outcome.NoContainer, Silksong().ToXbox("user1.dat").Outcome);

            string problem;
            string[] names = Profile("HollowKnightSilksong").Single().NewContainerNames("user1.dat", TranslationSimulator.XboxProfileID, out problem);
            Assert.Null(problem);
            Assert.Equal(new[] { "save1", "save1" }, names);
        }

        [Fact]
        public void Silksong_XboxSlot4_BecomesANewPCFile()
        {
            var toNonXbox = Silksong().ToNonXbox(new XboxFile("save4", "save4", "user4.dat"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal("user4.dat", toNonXbox.PathOnDisk);
        }

        [Fact]
        public void Silksong_SameSlotOnBothSides_ReplacesTheOtherFile()
        {
            var simulator = new TranslationSimulator(Profile("HollowKnightSilksong"), SilksongXboxFiles, SilksongUserFolderFiles().Concat(new[] { "user4.dat" }).ToArray());

            var toXbox = simulator.ToXbox("user4.dat");
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("save4", toXbox.XboxFile.ContainerName1);
            Assert.Equal("user4.dat", toXbox.XboxFile.FileID);

            var toNonXbox = simulator.ToNonXbox(new XboxFile("save4", "save4", "user4.dat"));
            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("user4.dat", toNonXbox.PathOnDisk);
        }

        [Theory]
        [InlineData("shared.dat")]
        [InlineData("user1.dat.bak1")]
        [InlineData("user1_1.0.28650.dat")]
        [InlineData("Restore_Points1\\NODELrestoreData1.dat")]
        [InlineData("Restore_Points1\\restoreData16.dat")]
        public void Silksong_PCFilesBesideTheSave_AreNotCovered(string path)
        {
            Assert.Equal(Outcome.NoTranslation, Silksong().ToXbox(path).Outcome);
        }

        [Theory]
        [InlineData("restore4", "NODELrestoreData1.dat")]
        [InlineData("restore4", "user4_1.0.30000.dat")]
        [InlineData("sharedData", "sharedData.dat")]
        public void Silksong_XboxFilesBesideTheSave_AreNotCovered(string container, string blob)
        {
            Assert.Equal(Outcome.NoTranslation, Silksong().ToNonXbox(new XboxFile(container, container, blob)).Outcome);
        }

        [Fact]
        public void Silksong_SaveListedFromTheFolderAbove_IsNotCovered()
        {
            // With the save location left at the folder above the user's own, as in the posted table,
            // the save is not found. The reporter has to pick the numbered folder.
            var simulator = new TranslationSimulator(Profile("HollowKnightSilksong"), SilksongXboxFiles, SilksongPostedFiles);

            Assert.Equal(Outcome.NoTranslation, simulator.ToXbox("6144\\user1.dat").Outcome);
        }

        #endregion

        #region Ori and the Will of the Wisps (#394)

        // The tables posted in #394. Game Pass keeps everything in one container, SaveGame, whose second
        // name the table shows as race-wellspring1AdjacentFriends, the name of one of its own blobs, so
        // the translation does not depend on it. Beside the save and its backups the container holds
        // settings, achievement caches and race leaderboards, which stay out.
        private const string OriContainer2 = "race-wellspring1AdjacentFriends";

        private static readonly string[] OriXboxBlobs =
        {
            "GameSettings", "UberState0", "UberState0_bkup0", "UberState0_bkup1", "UberState0_bkup2", "UberState0_bkup3",
            "UberState0_bkup4", "UberState0_bkup5", "UberState0_bkup6", "UberState0_bkup7", "UberState0_bkup8", "UberState0_bkup9",
            "cacheForliveuser-2596271570908535GrdkAchievements", "cacheForliveuser-2596271570908535PlayFabAchievements",
            "cacheForliveuser-2596271570908535PlayFabAchievements.bindata", "cacheForliveuser-2596271570908535PlayFabStatistics",
            "cacheForliveuser-2596271570908535PlayFabStatistics.bindata", "cacheForliveuser-2596271570908535XboxOneAchievements.bindata",
            "race-desert1AdjacentFriends", "race-desert1AdjacentFriends.bindata", "race-desert1AdjacentFriendsOverall.bindata",
            "race-desert1AdjacentMyScore.bindata", "race-desert1AdjacentOverall.bindata", "race-hornbugNormal1AdjacentFriends",
            "race-kwolok1AdjacentFriends", "race-kwolok1AdjacentFriends.bindata", "race-kwolok1AdjacentFriendsOverall.bindata",
            "race-kwolok1AdjacentMyScore.bindata", "race-kwolok1AdjacentOverall.bindata", "race-kwolokBossNormal1AdjacentFriends",
            "race-lumaPools1AdjacentFriends", "race-lumaPools1AdjacentFriends.bindata", "race-lumaPools1AdjacentFriendsOverall.bindata",
            "race-lumaPools1AdjacentMyScore.bindata", "race-lumaPools1AdjacentOverall.bindata", "race-watermillEscape1AdjacentFriends",
            "race-wellspring1AdjacentFriends", "race-wellspring1AdjacentFriends.bindata", "race-wellspring1AdjacentFriendsOverall.bindata",
            "race-wellspring1AdjacentMyScore.bindata", "race-wellspring1AdjacentOverall.bindata", "race-wind1AdjacentMyScore.bindata"
        };

        private static readonly string[] OriSteamFiles =
        {
            "cacheForsteamUser-76561197970322902PlayFabAchievements.bindata", "cacheForsteamUser-76561197970322902PlayFabStatistics.bindata",
            "cacheForsteamUser-76561197970322902SteamAchievements.bindata", "ClockSkew.bindata", "ControllerButtonRemaps.txt",
            "KeyRebindings.txt", "saveFile0.uberstate", "saveFile0_bkup0.uberstate", "settings.bin", "steam_autocloud.vdf"
        };

        private static TranslationSimulator OriWillOfTheWisps()
        {
            var xboxFiles = OriXboxBlobs.Select(b => new XboxFile("SaveGame", OriContainer2, b)).ToArray();
            return new TranslationSimulator(Profile("OriAndTheWillOfTheWisps"), xboxFiles, OriSteamFiles);
        }

        [Theory]
        [InlineData("UberState0", "saveFile0.uberstate")]
        [InlineData("UberState0_bkup0", "saveFile0_bkup0.uberstate")]
        public void Ori_SaveOnBothSides_MapsBothWays(string blob, string file)
        {
            TranslationSimulator game = OriWillOfTheWisps();

            var toNonXbox = game.ToNonXbox(new XboxFile("SaveGame", OriContainer2, blob));
            var toXbox = game.ToXbox(file);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(file, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(new XboxFile("SaveGame", OriContainer2, blob).ToString(), toXbox.XboxFile.ToString());
        }

        [Fact]
        public void Ori_XboxBackupMissingOnSteam_IsCreated()
        {
            var result = OriWillOfTheWisps().ToNonXbox(new XboxFile("SaveGame", OriContainer2, "UberState0_bkup9"));

            Assert.Equal(Outcome.NewFile, result.Outcome);
            Assert.Equal("saveFile0_bkup9.uberstate", result.RelativePath);
        }

        [Theory]
        [InlineData("GameSettings")]
        [InlineData("cacheForliveuser-2596271570908535GrdkAchievements")]
        [InlineData("race-wellspring1AdjacentFriends")]
        [InlineData("race-desert1AdjacentMyScore.bindata")]
        public void Ori_XboxFilesBesideTheSave_AreNotCovered(string blob)
        {
            Assert.Equal(Outcome.NoTranslation, OriWillOfTheWisps().ToNonXbox(new XboxFile("SaveGame", OriContainer2, blob)).Outcome);
        }

        [Theory]
        [InlineData("settings.bin")]
        [InlineData("KeyRebindings.txt")]
        [InlineData("steam_autocloud.vdf")]
        [InlineData("cacheForsteamUser-76561197970322902SteamAchievements.bindata")]
        public void Ori_SteamFilesBesideTheSave_AreNotCovered(string path)
        {
            Assert.Equal(Outcome.NoTranslation, OriWillOfTheWisps().ToXbox(path).Outcome);
        }

        #endregion

        #region Dune: Awakening (#303, #304)

        // Each folder of the other version's save is a container: userdatastorage for the top folder,
        // userdatastorage/<folder> for the ones below it, with no second name, and each file is a blob of
        // its own name. The prd_i3d containers and prd-i3d folders are caches of online worlds, named
        // differently on each store, and are not covered.
        private static readonly string[] DuneSoloFiles =
        {
            "CcAndPbeCheckpoint.json", "CharacterData.json", "ClothedAppearance.json", "CurrentDimension",
            "FactionId.json", "Level.json", "LoreObjectHistory.json", "MostRecentDimension", "WornItems.json"
        };

        private static readonly string[] DuneClientData =
        {
            "03762f54ae8f395c1b657a440c65a855.data", "c3b654a99de63b278451a510c781427a.data",
            "f7abac98e71721896487ba1b3e115532.data"
        };

        private static string[] DuneAutosaves()
        {
            return Enumerable.Range(0, 10).SelectMany(n => new[] { n + ".bak", n + ".meta" }).ToArray();
        }

        // The 40 Game Pass files the translation covers, as posted in #303.
        private static XboxFile[] DuneCoveredXboxFiles()
        {
            var files = new List<XboxFile>();
            foreach (string f in new[] { "CharacterList.json", "LastCharacter.json", "game.db", "game_prepatch.db" })
                files.Add(new XboxFile("userdatastorage", "", f));
            foreach (string f in new[] { "326ab402b243d997091e17fb308838b1.data", "c2326036bfe27a416c84a6e1bed1f2cb.data" })
                files.Add(new XboxFile("userdatastorage/ClientPersistence", "", f));
            foreach (string f in DuneSoloFiles)
                files.Add(new XboxFile("userdatastorage/SOLO", "", f));
            foreach (string f in DuneClientData)
                files.Add(new XboxFile("userdatastorage/SOLO/ClientPersistence", "", f));
            foreach (string f in new[] { "DeepDesert_FogOfWarTrail.data", "HaggaBasin_FogOfWarTrail.data" })
                files.Add(new XboxFile("userdatastorage/SOLO/FogOfWar", "", f));
            foreach (string f in DuneAutosaves())
                files.Add(new XboxFile("userdatastorage/autosave", "", f));
            return files.ToArray();
        }

        private static XboxFile[] DuneOnlineCacheXboxFiles()
        {
            const string cache = "userdatastorage/prd_i3d_jp_tokyo_enlightened_mesa";
            var files = new List<XboxFile>();
            foreach (string f in new[] { "CcAndPbeCheckpoint.json", "CharacterData.json", "ClothedAppearance.json", "CurrentDimension",
                                         "FactionId.json", "Level.json", "MostRecentDimension", "NpeCheckpointId.json", "WornItems.json" })
                files.Add(new XboxFile(cache, "", f));
            foreach (string f in DuneClientData)
                files.Add(new XboxFile(cache + "/ClientPersistence", "", f));
            files.Add(new XboxFile(cache + "/FogOfWar", "", "HaggaBasin_FogOfWarTrail.data"));
            return files.ToArray();
        }

        private static readonly string[] DuneOnlineCacheFolders = { "prd-i3d-hk-hong-kong-old-ayre", "prd-i3d-jp-tokyo-frozen-stratovolcano" };

        private static string[] DuneNonXboxFiles()
        {
            var files = new List<string> { "CharacterList.json", "game.db", "game_prepatch.db", "LastCharacter.json" };
            files.AddRange(DuneAutosaves().Select(f => "autosave\\" + f));
            files.Add("ClientPersistence\\326ab402b243d997091e17fb308838b1.data");
            files.Add("ClientPersistence\\c2326036bfe27a416c84a6e1bed1f2cb.data");
            foreach (string folder in DuneOnlineCacheFolders)
            {
                files.AddRange(DuneSoloFiles.Select(f => folder + "\\" + f));
                files.AddRange(DuneClientData.Select(f => folder + "\\ClientPersistence\\" + f));
                files.Add(folder + "\\FogOfWar\\HaggaBasin_FogOfWarTrail.data");
            }
            files.AddRange(DuneSoloFiles.Select(f => "SOLO\\" + f));
            files.Add("SOLO\\NpeCheckpointId.json");
            files.AddRange(DuneClientData.Select(f => "SOLO\\ClientPersistence\\" + f));
            files.Add("SOLO\\FogOfWar\\HaggaBasin_FogOfWarTrail.data");
            return files.ToArray();
        }

        private static TranslationSimulator DuneAwakening()
        {
            return new TranslationSimulator(Profile("DuneAwakening"),
                DuneCoveredXboxFiles().Concat(DuneOnlineCacheXboxFiles()).ToArray(), DuneNonXboxFiles());
        }

        private static string DunePathFor(XboxFile file)
        {
            string folder = file.ContainerName1.Substring("userdatastorage".Length).TrimStart('/').Replace('/', '\\');
            return folder.Length == 0 ? file.FileID : folder + "\\" + file.FileID;
        }

        [Fact]
        public void Dune_CoversTheFortyFilesTheContributorCopied()
        {
            Assert.Equal(40, DuneCoveredXboxFiles().Length);
        }

        [Fact]
        public void Dune_XboxSave_GoesToTheFileOfTheSameNameInTheMatchingFolder()
        {
            var sim = DuneAwakening();
            foreach (XboxFile file in DuneCoveredXboxFiles())
            {
                var toNonXbox = sim.ToNonXbox(file);
                Assert.Equal(DunePathFor(file), toNonXbox.PathOnDisk);
                // The Steam save in #303 has no Deep Desert fog of war yet, so that one file is created.
                Assert.Equal(file.FileID == "DeepDesert_FogOfWarTrail.data" ? Outcome.NewFile : Outcome.ExistingFile, toNonXbox.Outcome);
            }
        }

        [Fact]
        public void Dune_PCSave_ReplacesTheBlobOfTheSameName()
        {
            // Each file must land in its own blob, not in the first blob of the container (#304).
            var sim = DuneAwakening();
            foreach (XboxFile file in DuneCoveredXboxFiles().Where(f => f.FileID != "DeepDesert_FogOfWarTrail.data"))
            {
                var toXbox = sim.ToXbox(DunePathFor(file));
                Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
                Assert.Equal(file.ContainerName1, toXbox.XboxFile.ContainerName1);
                Assert.Equal(file.FileID, toXbox.XboxFile.FileID);
            }
        }

        [Fact]
        public void Dune_PCOnlyFile_BecomesANewBlobOfItsOwnName()
        {
            var toXbox = DuneAwakening().ToXbox("SOLO\\NpeCheckpointId.json");

            Assert.Equal(Outcome.NewFile, toXbox.Outcome);
            Assert.Equal("userdatastorage/SOLO", toXbox.XboxFile.ContainerName1);
            Assert.Equal("NpeCheckpointId.json", toXbox.NewFileID);
        }

        [Fact]
        public void Dune_OnlineWorldCaches_AreNotCovered()
        {
            var sim = DuneAwakening();
            foreach (XboxFile file in DuneOnlineCacheXboxFiles())
                Assert.Equal(Outcome.NoTranslation, sim.ToNonXbox(file).Outcome);
            foreach (string path in DuneNonXboxFiles().Where(p => p.StartsWith("prd-i3d-")))
                Assert.Equal(Outcome.NoTranslation, sim.ToXbox(path).Outcome);
        }

        #endregion

        #region FINAL FANTASY VII REBIRTH (#396)

        // The tables posted in #396. Game Pass keeps each save as a container named like the Steam file,
        // with no second name, holding one Data blob. The Steam folder has three numbered saves more than
        // the Xbox one, and a device file and steam_autocloud.vdf that stay out, as the device file did
        // for FINAL FANTASY VII REMAKE (#180).
        private static readonly XboxFile[] FF7RebirthXboxFiles =
        {
            new XboxFile("ff7rebirth000", "", "Data"),
            new XboxFile("ff7rebirth001", "", "Data"),
            new XboxFile("ff7rebirthcommon", "", "Data"),
        };

        private static readonly string[] FF7RebirthSteamFiles =
        {
            "ff7rebirth000.sav", "ff7rebirth001.sav", "ff7rebirth002.sav", "ff7rebirth003.sav", "ff7rebirth004.sav",
            "ff7rebirthcommon.sav", "ff7rebirthdevice.sav", "steam_autocloud.vdf"
        };

        private static TranslationSimulator FinalFantasyVIIRebirth()
        {
            return new TranslationSimulator(Profile("FinalFantasyVIIRebirth"), FF7RebirthXboxFiles, FF7RebirthSteamFiles);
        }

        [Theory]
        [InlineData("ff7rebirth000", "ff7rebirth000.sav")]
        [InlineData("ff7rebirth001", "ff7rebirth001.sav")]
        [InlineData("ff7rebirthcommon", "ff7rebirthcommon.sav")]
        public void FF7Rebirth_SaveOnBothSides_MapsBothWays(string container, string file)
        {
            TranslationSimulator game = FinalFantasyVIIRebirth();

            var toXbox = game.ToXbox(file);
            var toNonXbox = game.ToNonXbox(new XboxFile(container, "", "Data"));

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(new XboxFile(container, "", "Data").ToString(), toXbox.XboxFile.ToString());
            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(file, toNonXbox.RelativePath);
        }

        [Theory]
        [InlineData("ff7rebirth002.sav", "ff7rebirth002")]
        [InlineData("ff7rebirth004.sav", "ff7rebirth004")]
        public void FF7Rebirth_SteamOnlySave_NeedsAContainerOfItsOwnName(string file, string container)
        {
            // From v.0.4.13 the tool asks whether to create the container.
            Assert.Equal(Outcome.NoContainer, FinalFantasyVIIRebirth().ToXbox(file).Outcome);

            string problem;
            string[] names = Profile("FinalFantasyVIIRebirth").Single().NewContainerNames(file, TranslationSimulator.XboxProfileID, out problem);
            Assert.Equal(new[] { container, "" }, names);
        }

        [Theory]
        [InlineData("ff7rebirthdevice.sav")]
        [InlineData("steam_autocloud.vdf")]
        public void FF7Rebirth_DeviceFileAndSteamCloudFile_AreLeftAlone(string file)
        {
            // Left uncovered, they are listed as left out before a transfer, and no container is offered.
            Assert.Equal(Outcome.NoTranslation, FinalFantasyVIIRebirth().ToXbox(file).Outcome);
        }

        #endregion

        #region DREDGE (#398)

        // The tables posted in #398, copying from Game Pass to Epic. One container, DredgeContainer under
        // both names, holds the save as DredgeSave_post_120_0 and a DredgeSaveMeta beside it. Epic keeps
        // dredge-save0.bin and a .bak of it. The meta blob and the .bak have nothing on the other side.
        private static readonly XboxFile[] DredgeXboxFiles =
        {
            new XboxFile("DredgeContainer", "DredgeContainer", "DredgeSaveMeta"),
            new XboxFile("DredgeContainer", "DredgeContainer", "DredgeSave_post_120_0"),
        };

        private static readonly string[] DredgeEpicFiles =
        {
            "dredge-save0.bin", "dredge-save0.bin.bak"
        };

        private static TranslationSimulator Dredge()
        {
            return new TranslationSimulator(Profile("Dredge"), DredgeXboxFiles, DredgeEpicFiles);
        }

        [Fact]
        public void Dredge_Save_MapsBothWays()
        {
            TranslationSimulator game = Dredge();
            XboxFile save = new XboxFile("DredgeContainer", "DredgeContainer", "DredgeSave_post_120_0");

            var toNonXbox = game.ToNonXbox(save);
            var toXbox = game.ToXbox("dredge-save0.bin");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("dredge-save0.bin", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(save.ToString(), toXbox.XboxFile.ToString());
        }

        [Fact]
        public void Dredge_MetaBlob_IsLeftAlone()
        {
            Assert.Equal(Outcome.NoTranslation, Dredge().ToNonXbox(new XboxFile("DredgeContainer", "DredgeContainer", "DredgeSaveMeta")).Outcome);
        }

        [Fact]
        public void Dredge_BackupFile_IsLeftAlone()
        {
            Assert.Equal(Outcome.NoTranslation, Dredge().ToXbox("dredge-save0.bin.bak").Outcome);
        }

        #endregion

        #region Brotato (#402)

        // The tables posted in #402, copying from Game Pass to Steam. Game Pass keeps one blob, named
        // default under both container names and as the blob ID. Steam keeps save_v3_0.json (progress),
        // run_v3_0.json (a run in progress), .bak copies of both, settings, a log and Steam's own file.
        // The blob is taken to be save_v3_0.json; run_v3_0.json is the other candidate.
        private static readonly XboxFile[] BrotatoXboxFiles =
        {
            new XboxFile("default", "default", "default"),
        };

        private static readonly string[] BrotatoSteamFiles =
        {
            "log.txt", "run_v3_0.json", "run_v3_0_01.json.bak", "save_v3_0.json",
            "save_v3_0_01.json.bak", "save_v3_0_02.json.bak", "save_v3_0_03.json.bak",
            "save_v3_0_04.json.bak", "save_v3_0_05.json.bak", "settings.json", "steam_autocloud.vdf"
        };

        private static TranslationSimulator Brotato()
        {
            return new TranslationSimulator(Profile("Brotato"), BrotatoXboxFiles, BrotatoSteamFiles);
        }

        [Fact]
        public void Brotato_Save_MapsBothWays()
        {
            TranslationSimulator game = Brotato();
            XboxFile save = new XboxFile("default", "default", "default");

            var toNonXbox = game.ToNonXbox(save);
            var toXbox = game.ToXbox("save_v3_0.json");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("save_v3_0.json", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(save.ToString(), toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("run_v3_0.json")]
        [InlineData("save_v3_0_01.json.bak")]
        [InlineData("settings.json")]
        [InlineData("log.txt")]
        [InlineData("steam_autocloud.vdf")]
        public void Brotato_OtherSteamFiles_AreLeftAlone(string file)
        {
            Assert.Equal(Outcome.NoTranslation, Brotato().ToXbox(file).Outcome);
        }

        #endregion

        #region 007 First Light (#408)

        // The tables posted in #408, copying from Game Pass to Steam. Each Xbox container holds a
        // "header" blob and a "save" blob; Steam keeps a folder of the same name under remote\ with
        // index.save and data.save. The first try paired save with data.save; the reporter said the game
        // threw the copied save away, so the pairing is now the other way round: save with index.save
        // and header with data.save.
        // The slots KntSlotSaveFile-N exist on Xbox only, and so does PC_SystemData, which is left out.
        private static readonly XboxFile[] FirstLightXboxFiles =
        {
            new XboxFile("KntProfileSaveFile", "KntProfileSaveFile", "header"),
            new XboxFile("KntProfileSaveFile", "KntProfileSaveFile", "save"),
            new XboxFile("KntProfileSaveFile-BCK-0", "KntProfileSaveFile-BCK-0", "header"),
            new XboxFile("KntProfileSaveFile-BCK-0", "KntProfileSaveFile-BCK-0", "save"),
            new XboxFile("KntProfileSaveFile-BCK-1", "KntProfileSaveFile-BCK-1", "header"),
            new XboxFile("KntProfileSaveFile-BCK-1", "KntProfileSaveFile-BCK-1", "save"),
            new XboxFile("KntSlotSaveFile-0", "KntSlotSaveFile-0", "header"),
            new XboxFile("KntSlotSaveFile-0", "KntSlotSaveFile-0", "save"),
            new XboxFile("KntSlotSaveFile-20", "KntSlotSaveFile-20", "header"),
            new XboxFile("KntSlotSaveFile-20", "KntSlotSaveFile-20", "save"),
            new XboxFile("KntSlotSaveFile-21", "KntSlotSaveFile-21", "header"),
            new XboxFile("KntSlotSaveFile-21", "KntSlotSaveFile-21", "save"),
            new XboxFile("LocalProfile", "LocalProfile", "header"),
            new XboxFile("LocalProfile", "LocalProfile", "save"),
            new XboxFile("PC_SystemData", "PC_SystemData", "header"),
            new XboxFile("PC_SystemData", "PC_SystemData", "save"),
            new XboxFile("SystemData", "SystemData", "header"),
            new XboxFile("SystemData", "SystemData", "save"),
        };

        private static readonly string[] FirstLightSteamFiles =
        {
            "remotecache.vdf",
            @"remote\KntProfileSaveFile\data.save", @"remote\KntProfileSaveFile\index.save",
            @"remote\KntProfileSaveFile-BCK-0\data.save", @"remote\KntProfileSaveFile-BCK-0\index.save",
            @"remote\KntProfileSaveFile-BCK-1\data.save", @"remote\KntProfileSaveFile-BCK-1\index.save",
            @"remote\LocalProfile\data.save", @"remote\LocalProfile\index.save",
            @"remote\SystemData\data.save", @"remote\SystemData\index.save",
        };

        private static TranslationSimulator FirstLight()
        {
            return new TranslationSimulator(Profile("007FirstLight"), FirstLightXboxFiles, FirstLightSteamFiles);
        }

        [Theory]
        [InlineData("KntProfileSaveFile", "save", @"remote\KntProfileSaveFile\index.save")]
        [InlineData("KntProfileSaveFile", "header", @"remote\KntProfileSaveFile\data.save")]
        [InlineData("KntProfileSaveFile-BCK-1", "save", @"remote\KntProfileSaveFile-BCK-1\index.save")]
        [InlineData("LocalProfile", "header", @"remote\LocalProfile\data.save")]
        [InlineData("SystemData", "save", @"remote\SystemData\index.save")]
        public void FirstLight_FilesOnBothSides_MapBothWays(string container, string blob, string steamFile)
        {
            TranslationSimulator game = FirstLight();
            XboxFile xbox = new XboxFile(container, container, blob);

            var toNonXbox = game.ToNonXbox(xbox);
            var toXbox = game.ToXbox(steamFile);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(steamFile, toNonXbox.PathOnDisk);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(xbox.ToString(), toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("KntSlotSaveFile-0", "save", @"remote\KntSlotSaveFile-0\index.save")]
        [InlineData("KntSlotSaveFile-20", "header", @"remote\KntSlotSaveFile-20\data.save")]
        [InlineData("KntSlotSaveFile-21", "save", @"remote\KntSlotSaveFile-21\index.save")]
        public void FirstLight_XboxOnlySlots_BecomeNewSteamFiles(string container, string blob, string steamFile)
        {
            var toNonXbox = FirstLight().ToNonXbox(new XboxFile(container, container, blob));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(steamFile, toNonXbox.PathOnDisk);
        }

        [Theory]
        [InlineData("header")]
        [InlineData("save")]
        public void FirstLight_PCSystemData_IsLeftAlone(string blob)
        {
            Assert.Equal(Outcome.NoTranslation, FirstLight().ToNonXbox(new XboxFile("PC_SystemData", "PC_SystemData", blob)).Outcome);
        }

        [Fact]
        public void FirstLight_RemoteCache_IsLeftAlone()
        {
            Assert.Equal(Outcome.NoTranslation, FirstLight().ToXbox("remotecache.vdf").Outcome);
        }

        #endregion

        #region REPLACED (#413)

        // The tables posted in #413 from v.0.4.17, copying from Game Pass to Steam. The container player1
        // holds player1.save and player1.backup, the names of the two Steam files. Each scene checkpoint
        // is a container player1_backups_<scene> holding one blob of that name with .save after it, and
        // Steam keeps it as player1_backups\<scene>.save. achievements.json and settings.json have no
        // Steam file in the posted table and are left out. Steam keeps the saves in a folder named
        // with the account's SteamID64, which the save location gives as <user-id_SteamID64>.
        private static readonly XboxFile[] ReplacedXboxFiles = new[]
        {
            new XboxFile("achievements", "achievements.json", "achievements.json"),
            new XboxFile("player1", "player1.backup", "player1.backup"),
            new XboxFile("player1", "player1.backup", "player1.save"),
        }.Concat(new[] { "1-2-5", "1-2-6", "1-2-7", "1-3-1", "1-3-2", "1-3-3", "1-3-4", "1-3-5", "1-3-6-1", "1-3-6-2", "1-3-7" }
            .Select(scene => ReplacedCheckpoint("Scene_" + scene)))
         .Concat(new[] { new XboxFile("settings", "settings.json", "settings.json") }).ToArray();

        private static XboxFile ReplacedCheckpoint(string scene)
        {
            string name = "player1_backups_" + scene;
            return new XboxFile(name, name + ".save", name + ".save");
        }

        // The non-Xbox table as posted, with the SteamID64 folder taken off: the entry's save location
        // ends in that folder.
        private static readonly string[] ReplacedSteamFiles =
        {
            "player1.backup",
            "player1.save",
            @"player1_backups\Scene_0-1-2.save",
        };

        private static TranslationSimulator Replaced()
        {
            return new TranslationSimulator(Profile("Replaced"), ReplacedXboxFiles, ReplacedSteamFiles);
        }

        [Fact]
        public void Replaced_PostedTable_HasFifteenXboxFiles()
        {
            Assert.Equal(15, ReplacedXboxFiles.Length);
        }

        [Theory]
        [InlineData("player1.save")]
        [InlineData("player1.backup")]
        public void Replaced_MainSave_MapsBothWays(string file)
        {
            TranslationSimulator game = Replaced();
            XboxFile xbox = new XboxFile("player1", "player1.backup", file);

            var toNonXbox = game.ToNonXbox(xbox);
            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(file, toNonXbox.PathOnDisk);

            var toXbox = game.ToXbox(file);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(xbox.ToString(), toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("Scene_1-2-5")]
        [InlineData("Scene_1-3-6-1")]
        [InlineData("Scene_1-3-7")]
        public void Replaced_XboxCheckpoints_BecomeNewSteamFiles(string scene)
        {
            var toNonXbox = Replaced().ToNonXbox(ReplacedCheckpoint(scene));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(@"player1_backups\" + scene + ".save", toNonXbox.PathOnDisk);
        }

        [Fact]
        public void Replaced_SteamCheckpoint_NeedsANewXboxContainer()
        {
            Assert.Equal(Outcome.NoContainer, Replaced().ToXbox(@"player1_backups\Scene_0-1-2.save").Outcome);

            string problem;
            string[] names = Profile("Replaced")[1].NewContainerNames(@"player1_backups\Scene_0-1-2.save", TranslationSimulator.XboxProfileID, out problem);
            Assert.Null(problem);
            Assert.Equal(new[] { "player1_backups_Scene_0-1-2", "player1_backups_Scene_0-1-2.save" }, names);
        }

        [Fact]
        public void Replaced_SteamCheckpointOnBothSides_ReplacesTheBlob()
        {
            var simulator = new TranslationSimulator(Profile("Replaced"), ReplacedXboxFiles, ReplacedSteamFiles.Concat(new[] { @"player1_backups\Scene_1-2-5.save" }).ToArray());

            var toXbox = simulator.ToXbox(@"player1_backups\Scene_1-2-5.save");
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(ReplacedCheckpoint("Scene_1-2-5").ToString(), toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("achievements", "achievements.json", "achievements.json")]
        [InlineData("settings", "settings.json", "settings.json")]
        public void Replaced_AchievementsAndSettings_AreLeftAlone(string container1, string container2, string blob)
        {
            Assert.Equal(Outcome.NoTranslation, Replaced().ToNonXbox(new XboxFile(container1, container2, blob)).Outcome);
        }

        #endregion

        #region South of Midnight (#415)

        // The tables posted in #415 from v.0.4.17, copying from Game Pass to Steam. The Xbox container
        // SaveSlots holds three blobs per slot, slotNNNN__Dat, __Env and __Img, and Steam keeps each as
        // SaveSlots\slotNNNN__<part>.dat in a folder named with the account's SteamID64. The first
        // version covered the slots only and left PlayerProfile out as settings; the reporter said the
        // game then looped back to its logos when loading the copied save, so PlayerProfile's
        // GameSettings blobs now go to PlayerProfile\GameSettings__<part>.dat as well.
        private static readonly XboxFile[] SouthOfMidnightXboxFiles = new[]
        {
            new XboxFile("PlayerProfile", "PlayerProfile", "GameSettings__Dat"),
            new XboxFile("PlayerProfile", "PlayerProfile", "GameSettings__Env"),
            new XboxFile("PlayerProfile", "PlayerProfile", "GameSettings__Img"),
            new XboxFile("SaveSlots", "SaveSlots", "slot0000__Dat"),
            new XboxFile("SaveSlots", "SaveSlots", "slot0000__Env"),
            new XboxFile("SaveSlots", "SaveSlots", "slot0000__Img"),
            new XboxFile("SaveSlots", "SaveSlots", "slot0001__Dat"),
            new XboxFile("SaveSlots", "SaveSlots", "slot0001__Env"),
            new XboxFile("SaveSlots", "SaveSlots", "slot0001__Img"),
        };

        private static readonly string[] SouthOfMidnightSteamFiles =
        {
            "steam_autocloud.vdf",
            @"PlayerProfile\GameSettings__Dat.dat",
            @"PlayerProfile\GameSettings__Env.dat",
            @"PlayerProfile\GameSettings__Img.dat",
            @"SaveSlots\slot0000__Dat.dat",
            @"SaveSlots\slot0000__Env.dat",
            @"SaveSlots\slot0000__Img.dat",
        };

        private static TranslationSimulator SouthOfMidnight()
        {
            return new TranslationSimulator(Profile("SouthOfMidnight"), SouthOfMidnightXboxFiles, SouthOfMidnightSteamFiles);
        }

        [Theory]
        [InlineData("Dat")]
        [InlineData("Env")]
        [InlineData("Img")]
        public void SouthOfMidnight_SlotOnBothSides_MapsBothWays(string part)
        {
            TranslationSimulator game = SouthOfMidnight();
            XboxFile xbox = new XboxFile("SaveSlots", "SaveSlots", "slot0000__" + part);
            string steam = @"SaveSlots\slot0000__" + part + ".dat";

            var toNonXbox = game.ToNonXbox(xbox);
            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(steam, toNonXbox.PathOnDisk);

            var toXbox = game.ToXbox(steam);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(xbox.ToString(), toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("Dat")]
        [InlineData("Env")]
        [InlineData("Img")]
        public void SouthOfMidnight_XboxOnlySlot_BecomesNewSteamFiles(string part)
        {
            var toNonXbox = SouthOfMidnight().ToNonXbox(new XboxFile("SaveSlots", "SaveSlots", "slot0001__" + part));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(@"SaveSlots\slot0001__" + part + ".dat", toNonXbox.PathOnDisk);
        }

        [Theory]
        [InlineData("GameSettings__Dat")]
        [InlineData("GameSettings__Env")]
        [InlineData("GameSettings__Img")]
        public void SouthOfMidnight_PlayerProfile_MapsBothWays(string blob)
        {
            TranslationSimulator game = SouthOfMidnight();
            XboxFile xbox = new XboxFile("PlayerProfile", "PlayerProfile", blob);
            string steam = @"PlayerProfile\" + blob + ".dat";

            var toNonXbox = game.ToNonXbox(xbox);
            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(steam, toNonXbox.PathOnDisk);

            var toXbox = game.ToXbox(steam);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(xbox.ToString(), toXbox.XboxFile.ToString());
        }

        [Fact]
        public void SouthOfMidnight_SteamCloudFile_IsLeftAlone()
        {
            Assert.Equal(Outcome.NoTranslation, SouthOfMidnight().ToXbox("steam_autocloud.vdf").Outcome);
        }

        #endregion

        #region DEATHLOOP (#422)

        // The tables posted in #422 from v.0.4.17, copying from Game Pass to the Epic Games Store. The
        // Xbox container SLOT01 holds save.dloop and title.data, and its second name is in the player's
        // language ("Progressi campagna" here), so the second name is left open. Epic keeps the same two
        // files under <account ID>\SLOT01\, and the account folder is the profile the user picks.
        private static readonly XboxFile[] DeathloopXboxFiles =
        {
            new XboxFile("SLOT01", "Progressi campagna", "save.dloop"),
            new XboxFile("SLOT01", "Progressi campagna", "title.data"),
        };

        private static readonly string[] DeathloopEpicFiles =
        {
            @"SLOT01\save.dloop",
            @"SLOT01\title.data",
        };

        private static TranslationSimulator Deathloop()
        {
            return new TranslationSimulator(Profile("Deathloop"), DeathloopXboxFiles, DeathloopEpicFiles);
        }

        [Theory]
        [InlineData("save.dloop")]
        [InlineData("title.data")]
        public void Deathloop_SlotFiles_MapBothWays(string file)
        {
            TranslationSimulator game = Deathloop();
            XboxFile xbox = new XboxFile("SLOT01", "Progressi campagna", file);
            string epic = @"SLOT01\" + file;

            var toNonXbox = game.ToNonXbox(xbox);
            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(epic, toNonXbox.PathOnDisk);

            var toXbox = game.ToXbox(epic);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(xbox.ToString(), toXbox.XboxFile.ToString());
        }

        [Fact]
        public void Deathloop_SlotOnXboxOnly_BecomesANewFolder()
        {
            var toNonXbox = Deathloop().ToNonXbox(new XboxFile("SLOT02", "Campaign Progress", "save.dloop"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(@"SLOT02\save.dloop", toNonXbox.PathOnDisk);
        }

        #endregion

        #region Sengoku Dynasty (#423)

        // The tables posted in #423 from v.0.4.17, copying from Steam to Game Pass. Each Xbox container
        // holds one blob, Data. The player save is PlayerSave_S<n>-D<n>-T<n>-UTC<yyyy_MM_dd-HH_mm_ss>.sav
        // on Steam and the container PlayerSS<n>D<n>T<n>U<yyMMddHHmmss> on Xbox. The other containers
        // (AutoSaveXSX, SaveGameMetaData, settings, tutorial) have no Steam file in the paste, so the
        // translation leaves them alone.
        private static readonly XboxFile[] SengokuDynastyXboxFiles =
        {
            new XboxFile("AutoSaveXSX", "AutoSaveXSX", "Data"),
            new XboxFile("PlayerSS0D0T1184U261225223625", "PlayerSS0D0T1184U261225223625", "Data"),
            new XboxFile("SaveGameMetaData", "SaveGameMetaData", "Data"),
            new XboxFile("SettingsSave", "SettingsSave", "Data"),
            new XboxFile("TutorialSave", "TutorialSave", "Data"),
            new XboxFile("VideoGameSettings", "VideoGameSettings", "Data"),
        };

        private static readonly string[] SengokuDynastySteamFiles =
        {
            "PlayerSave_S0-D0-T73-UTC2026_10_09-17_52_22.sav",
        };

        private static TranslationSimulator SengokuDynasty()
        {
            return new TranslationSimulator(Profile("SengokuDynasty"), SengokuDynastyXboxFiles, SengokuDynastySteamFiles);
        }

        [Fact]
        public void SengokuDynasty_SteamSave_NeedsANewContainer()
        {
            var toXbox = SengokuDynasty().ToXbox("PlayerSave_S0-D0-T73-UTC2026_10_09-17_52_22.sav");

            Assert.Equal(Outcome.NoContainer, toXbox.Outcome);
        }

        [Fact]
        public void SengokuDynasty_SteamSave_NamesItsContainer()
        {
            FileTranslation t = Profile("SengokuDynasty")[0];
            var named = new List<XboxFile> { new XboxFile("PlayerSS0D0T73U261009175222", "PlayerSS0D0T73U261009175222", "Data") };
            var game = new TranslationSimulator(new[] { t }, named, SengokuDynastySteamFiles);

            var toXbox = game.ToXbox("PlayerSave_S0-D0-T73-UTC2026_10_09-17_52_22.sav");

            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(named[0].ToString(), toXbox.XboxFile.ToString());
        }

        [Fact]
        public void SengokuDynasty_XboxSave_BecomesASteamFile()
        {
            var toNonXbox = SengokuDynasty().ToNonXbox(new XboxFile("PlayerSS0D0T1184U261225223625", "PlayerSS0D0T1184U261225223625", "Data"));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal("PlayerSave_S0-D0-T1184-UTC2026_12_25-22_36_25.sav", toNonXbox.PathOnDisk);
        }

        [Theory]
        [InlineData("AutoSaveXSX")]
        [InlineData("SaveGameMetaData")]
        [InlineData("SettingsSave")]
        [InlineData("TutorialSave")]
        [InlineData("VideoGameSettings")]
        public void SengokuDynasty_OtherContainers_AreLeftAlone(string container)
        {
            Assert.Equal(Outcome.NoTranslation, SengokuDynasty().ToNonXbox(new XboxFile(container, container, "Data")).Outcome);
        }

        #endregion

        #region Two Point Hospital (#430)

        private static readonly string[] TwoPointHospitalXboxIDs =
        {
            "Saves\\Slot1\\901.sav", "Saves\\Slot1\\901.sav.2.bak", "Saves\\Slot1\\902.sav", "Saves\\Slot1\\902.sav.2.bak",
            "Saves\\Slot1\\903.sav", "Saves\\Slot1\\903.sav.2.bak", "Saves\\Slot1\\904.sav", "Saves\\Slot1\\904.sav.2.bak",
            "Saves\\Slot1\\916.sav", "Saves\\Slot1\\916.sav.2.bak", "Saves\\Slot1\\career.csav", "Saves\\Slot1\\career.csav.2.bak",
            "preferences.json", "user_profile.sav",
        };

        private static readonly string[] TwoPointHospitalEpicFiles =
        {
            "preferences.json", "user_profile.sav", "EOSCache\\eos_cache.tsav",
            "Saves\\Slot1\\career.csav", "Saves\\Slot1\\career.csav.2.bak", "Saves\\Slot1\\career.csav.3.bak",
        };

        private static TranslationSimulator TwoPointHospital()
        {
            var xboxFiles = TwoPointHospitalXboxIDs.Select(id => new XboxFile("TPHCONTAINER", "TPHCONTAINER", id)).ToArray();
            return new TranslationSimulator(Profile("TwoPointHospital"), xboxFiles, TwoPointHospitalEpicFiles);
        }

        [Theory]
        [InlineData("Saves\\Slot1\\career.csav")]
        [InlineData("Saves\\Slot1\\career.csav.2.bak")]
        public void TwoPointHospital_SaveOnBothSides_MapsBothWays(string path)
        {
            TranslationSimulator game = TwoPointHospital();

            var toNonXbox = game.ToNonXbox(new XboxFile("TPHCONTAINER", "TPHCONTAINER", path));
            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.RelativePath);

            var toXbox = game.ToXbox(path);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(path, toXbox.XboxFile.FileID);
        }

        [Theory]
        [InlineData("Saves\\Slot1\\901.sav")]
        [InlineData("Saves\\Slot1\\916.sav.2.bak")]
        public void TwoPointHospital_XboxOnlySave_IsCreatedInTheSlotFolder(string path)
        {
            var result = TwoPointHospital().ToNonXbox(new XboxFile("TPHCONTAINER", "TPHCONTAINER", path));

            Assert.Equal(Outcome.NewFile, result.Outcome);
            Assert.Equal(path, result.PathOnDisk);
        }

        [Fact]
        public void TwoPointHospital_EpicOnlyBackup_IsAddedToTheContainer()
        {
            var result = TwoPointHospital().ToXbox("Saves\\Slot1\\career.csav.3.bak");

            Assert.Equal(Outcome.NewFile, result.Outcome);
            Assert.Equal("Saves\\Slot1\\career.csav.3.bak", result.NewFileID);
        }

        [Theory]
        [InlineData("preferences.json")]
        [InlineData("user_profile.sav")]
        public void TwoPointHospital_SettingsAndProfile_AreLeftAlone(string file)
        {
            TranslationSimulator game = TwoPointHospital();

            Assert.Equal(Outcome.NoTranslation, game.ToNonXbox(new XboxFile("TPHCONTAINER", "TPHCONTAINER", file)).Outcome);
            Assert.Equal(Outcome.NoTranslation, game.ToXbox(file).Outcome);
        }

        [Fact]
        public void TwoPointHospital_EpicCache_IsNotSentToXbox()
        {
            Assert.Equal(Outcome.NoTranslation, TwoPointHospital().ToXbox("EOSCache\\eos_cache.tsav").Outcome);
        }

        #endregion

        #region Power Rangers: Battle for the Grid (#432)

        // As posted: one Xbox container USER holding one blob USER, and All.sav in the Steam save folder.
        private static TranslationSimulator PowerRangersBattleForTheGrid(params string[] steamFiles)
        {
            return new TranslationSimulator(Profile("PowerRangersBattleForTheGrid"), new[] { new XboxFile("USER", "", "USER") }, steamFiles);
        }

        [Fact]
        public void PowerRangersBattleForTheGrid_Save_MapsBothWays()
        {
            TranslationSimulator game = PowerRangersBattleForTheGrid("All.sav");

            var toNonXbox = game.ToNonXbox(new XboxFile("USER", "", "USER"));
            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("All.sav", toNonXbox.RelativePath);

            var toXbox = game.ToXbox("All.sav");
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal("USER", toXbox.XboxFile.FileID);
        }

        [Fact]
        public void PowerRangersBattleForTheGrid_NoSteamSaveYet_IsCreated()
        {
            var result = PowerRangersBattleForTheGrid().ToNonXbox(new XboxFile("USER", "", "USER"));

            Assert.Equal(Outcome.NewFile, result.Outcome);
            Assert.Equal("All.sav", result.PathOnDisk);
        }

        [Fact]
        public void PowerRangersBattleForTheGrid_DotIsNotAWildcard()
        {
            Assert.Equal(Outcome.NoTranslation, PowerRangersBattleForTheGrid("Allxsav").ToXbox("Allxsav").Outcome);
        }

        #endregion

        #region ASTRONEER (#448, #449)

        // The tables posted in #449, copying from Game Pass to Steam. UE4SaveGameFileContainer, under
        // both names, holds each world as a blob named NAME$yyyy.MM.dd-HH.mm.ss. Steam keeps a world
        // as that name with .savegame after it, beside PersistentLocalPlayerData.savecfg. The two
        // UE4Config containers hold settings and are left out.
        private static readonly XboxFile[] AstroneerXboxFiles =
        {
            new XboxFile("UE4ConfigFileContainerUWP", "UE4ConfigFileContainerUWP", "GameUserSettings"),
            new XboxFile("UE4ConfigFileContainerUWP", "UE4ConfigFileContainerUWP", "PersistentLocalPlayerData"),
            new XboxFile("UE4ConfigFileContainerXboxOne", "UE4ConfigFileContainerXboxOne", "PersistentLocalPlayerData"),
            new XboxFile("UE4SaveGameFileContainer", "UE4SaveGameFileContainer", "SADRA09JADIDI$2023.06.29-00.11.48"),
            new XboxFile("UE4SaveGameFileContainer", "UE4SaveGameFileContainer", "SAVE_1$2022.08.13-12.27.30"),
        };

        private static readonly string[] AstroneerSteamFiles =
        {
            "PersistentLocalPlayerData.savecfg", "SAVE_1$2026.12.27-14.29.17.savegame"
        };

        private static TranslationSimulator Astroneer()
        {
            return new TranslationSimulator(Profile("Astroneer"), AstroneerXboxFiles, AstroneerSteamFiles);
        }

        [Theory]
        [InlineData("SADRA09JADIDI$2023.06.29-00.11.48")]
        [InlineData("SAVE_1$2022.08.13-12.27.30")]
        public void Astroneer_XboxWorld_BecomesASteamSaveOfTheSameName(string blob)
        {
            var result = Astroneer().ToNonXbox(new XboxFile("UE4SaveGameFileContainer", "UE4SaveGameFileContainer", blob));

            // The time in the name differs from the Steam world's, so each world is a new file beside it.
            Assert.Equal(Outcome.NewFile, result.Outcome);
            Assert.Equal(blob + ".savegame", result.PathOnDisk);
        }

        [Fact]
        public void Astroneer_SteamWorld_BecomesABlobOfTheSameName()
        {
            var result = Astroneer().ToXbox("SAVE_1$2026.12.27-14.29.17.savegame");

            Assert.Equal(Outcome.NewFile, result.Outcome);
            Assert.Equal("SAVE_1$2026.12.27-14.29.17", result.NewFileID);
        }

        [Fact]
        public void Astroneer_SameWorldOnBothSides_MapsBothWays()
        {
            TranslationSimulator game = new TranslationSimulator(Profile("Astroneer"), AstroneerXboxFiles, new[] { "SAVE_1$2022.08.13-12.27.30.savegame" });
            XboxFile world = new XboxFile("UE4SaveGameFileContainer", "UE4SaveGameFileContainer", "SAVE_1$2022.08.13-12.27.30");

            var toNonXbox = game.ToNonXbox(world);
            var toXbox = game.ToXbox("SAVE_1$2022.08.13-12.27.30.savegame");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal("SAVE_1$2022.08.13-12.27.30.savegame", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(world.ToString(), toXbox.XboxFile.ToString());
        }

        [Theory]
        [InlineData("UE4ConfigFileContainerUWP", "GameUserSettings")]
        [InlineData("UE4ConfigFileContainerUWP", "PersistentLocalPlayerData")]
        [InlineData("UE4ConfigFileContainerXboxOne", "PersistentLocalPlayerData")]
        public void Astroneer_Settings_AreLeftAlone(string container, string blob)
        {
            Assert.Equal(Outcome.NoTranslation, Astroneer().ToNonXbox(new XboxFile(container, container, blob)).Outcome);
        }

        [Fact]
        public void Astroneer_SteamSettingsFile_IsLeftAlone()
        {
            Assert.Equal(Outcome.NoTranslation, Astroneer().ToXbox("PersistentLocalPlayerData.savecfg").Outcome);
        }

        #endregion

        #region Grounded 2 (#457)

        // The tables posted in #457, copying from Game Pass to Steam. Each Xbox save is a container
        // named ID-<world>-<save>, under both names, holding HeaderData, ScreenshotData and WorldState.
        // Steam keeps a save as a folder (ID-<world>)(<save>) of six files. Only the save made on
        // quitting, LOGOUT, has a Steam folder name that follows from the container's: the others
        // are named after the game time and the area. HostPlayer, Options and Player_* have no blob.
        private const string GroundedXboxWorld = "179316834B169D8547752E8D5BE92502";
        private const string GroundedSteamWorld = "B4C8C0BD440CC8D6ED0694BB26CEE057";

        private static readonly string[] GroundedXboxSaves =
        {
            "31610C954D24B60E37F053B81352C1D8", "705B8B72474F4818693D4F95AD008721", "7395631543F2DBD74517A2B82F147B9E",
            "74A738BE4FCE1AF24A9E69A95C17ADE7", "89FBE4B6446477FD06DA529CA5CDC07D", "AD992EF44AF6157E7F75E0A95A1EFEA1",
            "AUTOSAVE-0", "AUTOSAVE-1", "AUTOSAVE-2", "D55C38C84ED43BE4036C4A8E7D0026DD", "DCFDF26E441996E341D6D495C5AB5C07",
            "E3A73BFC44559894285B5A9A76E37218", "EB4860DB4DAC2613A4169BAF21B1969C", "LOGOUT"
        };

        private static readonly string[] GroundedSaveFiles =
        {
            "HostPlayer.csav", "Options.csav", "Player_B87015F70BA82926.C0BB2A6F56292D11.76561197990258305.csav",
            "SaveGameHeaderData.savheader", "SaveGameScreenshot.jpg", "World.csav"
        };

        private static XboxFile[] GroundedXboxFiles(string world)
        {
            var files = new System.Collections.Generic.List<XboxFile>();
            foreach (string save in GroundedXboxSaves)
            {
                string container = "ID-" + world + "-" + save;
                foreach (string blob in new[] { "HeaderData", "ScreenshotData", "WorldState" })
                {
                    files.Add(new XboxFile(container, container, blob));
                }
            }
            files.Add(new XboxFile("MaineGameUserSettings", "MaineGameUserSettings", "Data"));
            return files.ToArray();
        }

        private static string[] GroundedSteamFiles(string world)
        {
            var files = new System.Collections.Generic.List<string> { "steam_autocloud.vdf" };
            foreach (string folder in new[] { "(ID-" + world + ")(GameTime-0d, 7m, 5s)(Area-Snackbar_OOF)", "(ID-" + world + ")(LOGOUT-SAVE)" })
            {
                foreach (string file in GroundedSaveFiles)
                {
                    files.Add(folder + "\\" + file);
                }
            }
            return files.ToArray();
        }

        private static TranslationSimulator Grounded2(string steamWorld)
        {
            return new TranslationSimulator(Profile("Grounded2"), GroundedXboxFiles(GroundedXboxWorld), GroundedSteamFiles(steamWorld));
        }

        [Theory]
        [InlineData("WorldState", "World.csav")]
        [InlineData("HeaderData", "SaveGameHeaderData.savheader")]
        [InlineData("ScreenshotData", "SaveGameScreenshot.jpg")]
        public void Grounded2_XboxLogoutSave_BecomesASteamSaveFolder(string blob, string file)
        {
            string container = "ID-" + GroundedXboxWorld + "-LOGOUT";
            var result = Grounded2(GroundedSteamWorld).ToNonXbox(new XboxFile(container, container, blob));

            // The world on Steam is another one, so the Xbox world becomes a folder beside it.
            Assert.Equal(Outcome.NewFile, result.Outcome);
            Assert.Equal("(ID-" + GroundedXboxWorld + ")(LOGOUT-SAVE)\\" + file, result.PathOnDisk);
        }

        [Theory]
        [InlineData("WorldState", "World.csav")]
        [InlineData("HeaderData", "SaveGameHeaderData.savheader")]
        [InlineData("ScreenshotData", "SaveGameScreenshot.jpg")]
        public void Grounded2_SameWorldOnBothSides_MapsBothWays(string blob, string file)
        {
            TranslationSimulator game = Grounded2(GroundedXboxWorld);
            string container = "ID-" + GroundedXboxWorld + "-LOGOUT";
            string path = "(ID-" + GroundedXboxWorld + ")(LOGOUT-SAVE)\\" + file;

            var toNonXbox = game.ToNonXbox(new XboxFile(container, container, blob));
            var toXbox = game.ToXbox(path);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(new XboxFile(container, container, blob).ToString(), toXbox.XboxFile.ToString());
        }

        [Fact]
        public void Grounded2_SteamLogoutSave_NeedsANewContainer()
        {
            var result = Grounded2(GroundedSteamWorld).ToXbox("(ID-" + GroundedSteamWorld + ")(LOGOUT-SAVE)\\World.csav");

            Assert.Equal(Outcome.NoContainer, result.Outcome);
        }

        [Fact]
        public void Grounded2_SteamLogoutSave_NamesItsContainer()
        {
            FileTranslation world = Profile("Grounded2")[0];
            world.XboxProfileID = TranslationSimulator.XboxProfileID;
            string problem;

            string[] names = world.NewContainerNames("(ID-" + GroundedSteamWorld + ")(LOGOUT-SAVE)\\World.csav", TranslationSimulator.XboxProfileID, out problem);

            Assert.Null(problem);
            Assert.Equal(new[] { "ID-" + GroundedSteamWorld + "-LOGOUT", "ID-" + GroundedSteamWorld + "-LOGOUT" }, names);
        }

        [Theory]
        [InlineData("31610C954D24B60E37F053B81352C1D8")]
        [InlineData("AUTOSAVE-0")]
        public void Grounded2_OtherXboxSaves_AreLeftAlone(string save)
        {
            string container = "ID-" + GroundedXboxWorld + "-" + save;
            Assert.Equal(Outcome.NoTranslation, Grounded2(GroundedSteamWorld).ToNonXbox(new XboxFile(container, container, "WorldState")).Outcome);
        }

        [Fact]
        public void Grounded2_Settings_AreLeftAlone()
        {
            Assert.Equal(Outcome.NoTranslation, Grounded2(GroundedSteamWorld).ToNonXbox(new XboxFile("MaineGameUserSettings", "MaineGameUserSettings", "Data")).Outcome);
        }

        [Theory]
        [InlineData("steam_autocloud.vdf")]
        [InlineData("(ID-B4C8C0BD440CC8D6ED0694BB26CEE057)(LOGOUT-SAVE)\\HostPlayer.csav")]
        [InlineData("(ID-B4C8C0BD440CC8D6ED0694BB26CEE057)(LOGOUT-SAVE)\\Options.csav")]
        [InlineData("(ID-B4C8C0BD440CC8D6ED0694BB26CEE057)(LOGOUT-SAVE)\\Player_B87015F70BA82926.C0BB2A6F56292D11.76561197990258305.csav")]
        [InlineData("(ID-B4C8C0BD440CC8D6ED0694BB26CEE057)(GameTime-0d, 7m, 5s)(Area-Snackbar_OOF)\\World.csav")]
        public void Grounded2_SteamFilesWithNoBlob_AreLeftAlone(string path)
        {
            Assert.Equal(Outcome.NoTranslation, Grounded2(GroundedSteamWorld).ToXbox(path).Outcome);
        }

        #endregion

        #region Frostpunk 2 (#464)

        // The tables posted in #464, copying from Game Pass to Steam. Each Xbox save is a container
        // under both names, holding a Data blob. The Steam side had no save yet. The reporter then
        // copied the newest blob over by hand, named after the blob's own file with .sav added, and
        // the Steam version loaded it. The names the Steam version gives its own saves are not known.
        private static readonly string[] Frostpunk2SteamFiles =
        {
            ".profile", "FrostPunk2SaveGame.sav", "GiulioAdriano.profile", "RUNE.profile", "SaveFiles.txt"
        };

        private static XboxFile Frostpunk2Container(string name)
        {
            return new XboxFile(name, name, "Data");
        }

        private static TranslationSimulator Frostpunk2(params string[] moreSteamFiles)
        {
            XboxFile[] xboxFiles = new[]
            {
                "AutoSave1", "AutoSave2", "ChapterSave_1", "ChapterSave_2", "ChapterSave_3",
                "GeneratedSave", "GeneratedSave_1", "GeneratedSave_2", "GeneratedSave_3"
            }.Select(Frostpunk2Container).ToArray();
            return new TranslationSimulator(Profile("Frostpunk2"), xboxFiles, Frostpunk2SteamFiles.Concat(moreSteamFiles).ToArray());
        }

        [Theory]
        [InlineData("AutoSave1")]
        [InlineData("AutoSave2")]
        [InlineData("ChapterSave_1")]
        [InlineData("ChapterSave_2")]
        [InlineData("ChapterSave_3")]
        [InlineData("GeneratedSave")]
        [InlineData("GeneratedSave_1")]
        [InlineData("GeneratedSave_2")]
        [InlineData("GeneratedSave_3")]
        public void Frostpunk2_XboxSave_BecomesASavFileOfTheSameName(string name)
        {
            var toNonXbox = Frostpunk2().ToNonXbox(Frostpunk2Container(name));

            Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
            Assert.Equal(name + ".sav", toNonXbox.PathOnDisk);
        }

        [Theory]
        [InlineData("AutoSave1")]
        [InlineData("ChapterSave_3")]
        [InlineData("GeneratedSave")]
        [InlineData("GeneratedSave_1")]
        public void Frostpunk2_SaveOnBothSides_MapsBothWays(string name)
        {
            TranslationSimulator game = Frostpunk2(name + ".sav");

            var toNonXbox = game.ToNonXbox(Frostpunk2Container(name));
            var toXbox = game.ToXbox(name + ".sav");

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(name + ".sav", toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(Frostpunk2Container(name).ToString(), toXbox.XboxFile.ToString());
        }

        [Fact]
        public void Frostpunk2_SteamFilesPosted_AreLeftAlone()
        {
            foreach (string path in Frostpunk2SteamFiles)
            {
                Assert.Equal(Outcome.NoTranslation, Frostpunk2().ToXbox(path).Outcome);
            }
        }

        #endregion

        #region For The King II (#469)

        // The tables posted in #469, copying from Game Pass to Steam, with the reporter's Xbox profile
        // ID replaced by the one TranslationSimulator.XboxProfileID stands for. The Steam list is the
        // second one posted, made after the reporter started a run there so that its file shows. What
        // the blobs of the "pre-" containers are is not known, and they have no translation.
        //
        // The reporter copied User.json over User.ftk2, and the runs to GameRuns under the ending .ftk2
        // that Steam gives its own. Neither worked. The profile has no translation since then, and the
        // runs keep the ending they have on Xbox, which is the other name they could need.
        private const string ForTheKingXboxID = "2533274790395905";

        private static readonly XboxFile ForTheKingProfile = ForTheKingFile("UserData-" + ForTheKingXboxID, "User.json");

        private static readonly XboxFile[] ForTheKingOtherXboxFiles =
        {
            ForTheKingFile("UserData-" + ForTheKingXboxID, "Blocklist.bin"),
            ForTheKingFile("pre-" + ForTheKingXboxID + "-3r6xulsigzfa3c6fefduv3an4m", "dc7d7a2e-4836-4a0d-8bc5-21474aec0de3.json"),
            ForTheKingFile("pre-" + ForTheKingXboxID + "-c5ulsfpiqjda7fl66itzn6v6he", "1768b915-e882-460f-957e-f22796fabe39.json"),
            ForTheKingFile("pre-" + ForTheKingXboxID + "-mgblffrlxvhftllxfzhxvdh3ie", "6182b296-2bbd-4e59-ad77-2e4f7a8cfb41.json"),
            ForTheKingFile("pre-" + ForTheKingXboxID + "-pu3kgbekjndv3p5ma2aqathlmi", "7d36a304-8a4b-475d-bfac-0681004ceb62.json")
        };

        // The last part of a run's container name is the run's ID again, its 16 bytes written in base 32.
        // A translation cannot work that out from the name of a Steam file.
        private static readonly XboxFile[] ForTheKingRuns =
        {
            ForTheKingFile("run-" + ForTheKingXboxID + "-atf5q64o4jbt7kjz6fi5uwyjc4", "04cbd87b-8ee2-433f-a939-f151da5b0917.ftk2z"),
            ForTheKingFile("run-" + ForTheKingXboxID + "-edw2julqzzbyri3jolyanlwz3y", "20eda4d1-70ce-4388-a369-72f006aed9de.ftk2z"),
            ForTheKingFile("run-" + ForTheKingXboxID + "-rbfzoutou5a7dkhk7nv3ti5bi4", "884b9752-6ea7-41f1-a8ea-fb6bb9a3a147.ftk2z"),
            ForTheKingFile("run-" + ForTheKingXboxID + "-tho5ssxhu5fgne3wbh6xhywalm", "99ddd94a-e7a7-4a66-9376-09fd73e2c05b.ftk2z")
        };

        private const string ForTheKingSteamRun = "GameRuns\\4ee0d949-17ec-46ce-bef1-ef4082f0481d.ftk2";

        private static readonly string[] ForTheKingSteamFiles =
        {
            "Blocklist.bin", "Player-prev.log", "Player.log", "steam_autocloud.vdf", "User.ftk2",
            "Backups\\User-backup-9cf5c5a5-2401-4daf-a4af-01f824143dda.ftk2",
            "Backups\\User-backup-e5de1d35-1cd3-412c-8031-35c4cccfda1f.ftk2",
            "BugReport\\2025-05-16 16-15-46.jpg", "BugReport\\2025-05-23 17-23-09.jpg",
            "BugReport\\2026-01-09 16-29-31.jpg", "BugReport\\2026-01-16 16-50-27.jpg",
            "BugReport\\2026-11-13 19-02-25.jpg", "BugReport\\2026-11-14 22-24-53.jpg",
            "BugReport\\2026-11-28 18-24-23.jpg", "BugReport\\2026-11-28 18-25-06.jpg",
            ForTheKingSteamRun
        };

        private static XboxFile ForTheKingFile(string container, string blob)
        {
            return new XboxFile(container, container, blob);
        }

        private static TranslationSimulator ForTheKingII()
        {
            return new TranslationSimulator(Profile("ForTheKingII"), ForTheKingOtherXboxFiles.Concat(ForTheKingRuns).Concat(new[] { ForTheKingProfile }).ToArray(), ForTheKingSteamFiles);
        }

        [Fact]
        public void ForTheKingII_Profile_IsLeftAlone()
        {
            Assert.Equal(Outcome.NoTranslation, ForTheKingII().ToNonXbox(ForTheKingProfile).Outcome);
            Assert.Equal(Outcome.NoTranslation, ForTheKingII().ToXbox("User.ftk2").Outcome);
        }

        [Fact]
        public void ForTheKingII_XboxRuns_GoToSteamUnderTheirOwnNames()
        {
            foreach (XboxFile run in ForTheKingRuns)
            {
                var toNonXbox = ForTheKingII().ToNonXbox(run);

                Assert.Equal(Outcome.NewFile, toNonXbox.Outcome);
                Assert.Equal("GameRuns\\" + run.FileID, toNonXbox.PathOnDisk);
            }
        }

        [Fact]
        public void ForTheKingII_OnlySteamRuns_AreLeftOutOfATransfer()
        {
            // The translation finds any run's container. In a save with a single run, a Steam run would
            // be added to the container of that other run, so the entry keeps Steam runs out.
            string fixture = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fixtures", "RequestedTranslations", "ForTheKingII.json");
            List<FileLeftOut> leftOut = JsonSerializer.Deserialize<GameInfo>(File.ReadAllText(fixture)).FilesLeftOut;

            Assert.Equal(new[] { ForTheKingSteamRun }, ForTheKingSteamFiles.Where(path => leftOut.Any(f => f.MatchesNonXbox(path))));
            foreach (XboxFile file in ForTheKingOtherXboxFiles.Concat(ForTheKingRuns).Concat(new[] { ForTheKingProfile }))
            {
                Assert.DoesNotContain(leftOut, f => f.MatchesXbox(file.ContainerName1, file.ContainerName2, file.FileID));
            }
            Assert.All(leftOut, f => Assert.Null(f.FindProblem()));
        }

        [Fact]
        public void ForTheKingII_OtherXboxFiles_AreLeftAlone()
        {
            foreach (XboxFile file in ForTheKingOtherXboxFiles)
            {
                Assert.Equal(Outcome.NoTranslation, ForTheKingII().ToNonXbox(file).Outcome);
            }
        }

        [Fact]
        public void ForTheKingII_OtherSteamFiles_AreLeftAlone()
        {
            foreach (string path in ForTheKingSteamFiles)
            {
                Assert.Equal(Outcome.NoTranslation, ForTheKingII().ToXbox(path).Outcome);
            }
        }

        #endregion

        #region NINJA GAIDEN 4 (#417)

        // The tables posted in #417, copying from Game Pass to Steam. With every file copied to the
        // one of its own name, the Steam version started again at the tutorial. The reporter then
        // found a description of a copy by hand that is said to work. It puts the save slots under the
        // same names, and the other, larger Xbox file in SystemData.vdf. That other file is taken to be
        // GameData.dat, the only blob that is not a slot. The reporter then confirmed that the
        // Steam version loads the save with its progress and unlocks, though not the chosen outfit.
        private static readonly string[] NinjaGaiden4Slots = Enumerable.Range(0, 9).Select(n => "SlotData_" + n + ".dat").ToArray();

        private static readonly string[] NinjaGaiden4SteamFiles =
            new[] { "GameData.dat", "steam_autocloud.vdf", "SystemData.vdf" }.Concat(NinjaGaiden4Slots).ToArray();

        private static XboxFile NinjaGaiden4File(string blob)
        {
            return new XboxFile("NINJAGAIDEN4", "NINJAGAIDEN4", blob);
        }

        private static TranslationSimulator NinjaGaiden4()
        {
            XboxFile[] xboxFiles = new[] { "GameData.dat" }.Concat(NinjaGaiden4Slots).Select(NinjaGaiden4File).ToArray();
            return new TranslationSimulator(Profile("NinjaGaiden4"), xboxFiles, NinjaGaiden4SteamFiles);
        }

        private static void AssertNinjaGaiden4Pair(string blob, string path)
        {
            var toNonXbox = NinjaGaiden4().ToNonXbox(NinjaGaiden4File(blob));
            var toXbox = NinjaGaiden4().ToXbox(path);

            Assert.Equal(Outcome.ExistingFile, toNonXbox.Outcome);
            Assert.Equal(path, toNonXbox.RelativePath);
            Assert.Equal(Outcome.ExistingFile, toXbox.Outcome);
            Assert.Equal(NinjaGaiden4File(blob).ToString(), toXbox.XboxFile.ToString());
        }

        [Fact]
        public void NinjaGaiden4_Slots_KeepTheirNames()
        {
            foreach (string slot in NinjaGaiden4Slots)
            {
                AssertNinjaGaiden4Pair(slot, slot);
            }
        }

        [Fact]
        public void NinjaGaiden4_GameData_PairsWithSystemData()
        {
            AssertNinjaGaiden4Pair("GameData.dat", "SystemData.vdf");
        }

        [Theory]
        [InlineData("GameData.dat")]
        [InlineData("steam_autocloud.vdf")]
        public void NinjaGaiden4_OtherSteamFiles_AreLeftAlone(string path)
        {
            Assert.Equal(Outcome.NoTranslation, NinjaGaiden4().ToXbox(path).Outcome);
        }

        #endregion
    }
}
