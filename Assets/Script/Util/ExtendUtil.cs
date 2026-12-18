using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExtendUtil
{
    public string ConvertToStringFromClass(EnumController.Class paramater)
    {
        switch (paramater)
        {
            case EnumController.Class.Ally:
                return "仲間";
            case EnumController.Class.Alien:
                return "エイリアン";
            case EnumController.Class.Broom:
                return "ほうき";
            case EnumController.Class.Captain:
                return "キャプテン";
            case EnumController.Class.Detective:
                return "探偵";
            case EnumController.Class.Deity:
                return "神格";
            case EnumController.Class.Dinosaur:
                return "恐竜";
            case EnumController.Class.Dragon:
                return "ドラゴン";
            case EnumController.Class.DreamBorn:
                return "ドリームボーン";
            case EnumController.Class.Fairy:
                return "妖精";
            case EnumController.Class.FloodBorn:
                return "フラッドボーン";
            case EnumController.Class.Gargoyle:
                return "ガーゴイル";
            case EnumController.Class.Giant:
                return "巨人";
            case EnumController.Class.Hero:
                return "ヒーロー";
            case EnumController.Class.Hunny:
                return "ハニー";
            case EnumController.Class.Hyena:
                return "ハイエナ";
            case EnumController.Class.HyperiaCity:
                return "ハイペリアシティ";
            case EnumController.Class.Illusion:
                return "イリュージョン";
            case EnumController.Class.Inventor:
                return "発明家";
            case EnumController.Class.King:
                return "王様";
            case EnumController.Class.Knight:
                return "騎士";
            case EnumController.Class.Madrigal:
                return "マドリガル家";
            case EnumController.Class.Mentor:
                return "導き手";
            case EnumController.Class.Monster:
                return "モンスター";
            case EnumController.Class.Musketeer:
                return "銃士";
            case EnumController.Class.Pirate:
                return "海賊";
            case EnumController.Class.Prince:
                return "プリンス";
            case EnumController.Class.Princess:
                return "プリンセス";
            case EnumController.Class.Puppy:
                return "子犬";
            case EnumController.Class.Queen:
                return "女王";
            case EnumController.Class.Racer:
                return "レーサー";
            case EnumController.Class.RedPanda:
                return "レッサーパンダ";
            case EnumController.Class.Robot:
                return "ロボット";
            case EnumController.Class.SevenDwarfs:
                return "7人の小人";
            case EnumController.Class.StoryBorn:
                return "ストーリーボーン";
            case EnumController.Class.Sorcerer:
                return "魔法使い";
            case EnumController.Class.Super:
                return "スーパー";
            case EnumController.Class.Team:
                return "チーム";
            case EnumController.Class.Tigger:
                return "ティガー";
            case EnumController.Class.Titan:
                return "タイタン";
            case EnumController.Class.Toy:
                return "トイ";
            case EnumController.Class.Villain:
                return "ヴィランズ";
            case EnumController.Class.Vineling:
                return "ヴァインリング";
            default:
                return "";
        }
    } 

    public string ConvertToStringFromExpantion(EnumController.Expansion paramater)
    {
        switch (paramater)
        {
            case EnumController.Expansion.TheFirstChapter:
                return "The First Chapter -物語の始まり-";
            case EnumController.Expansion.RiseOfTheFloodBorn:
                return "Rise of the Floodborn -フラッドボーンの渾沌-";
            case EnumController.Expansion.IntoTheInkLands:
                return "Into the Inklands -インクランド探訪-";
            case EnumController.Expansion.UrsulasReturn:
                return "Ursula's Return -逆襲のアースラ-";
            case EnumController.Expansion.ShimmeringSkies:
                return "Shimmering Skies -星々の輝き-";
            case EnumController.Expansion.AzuriteSea:
                return "Azurite Sea -大いなるアズライト-";
            case EnumController.Expansion.ArchaziasIsland:
                return "Archazias Island -アーケイジアと魔法の島-";
            case EnumController.Expansion.ReignOfJafar:
                return "Reign of Jafar -ジャファーの王権-";
            case EnumController.Expansion.Fabled_vol1:
                return "Fabled -物語のおもいで- vol.1";
            case EnumController.Expansion.Fabled_vol2:
                return "Fabled -物語のおもいで- vol.2";
            case EnumController.Expansion.WinterSpellInTheWell:
                return "Winter Spell in the Well -キュレーターズ・ライブラリー-";
            case EnumController.Expansion.WinterSpell:
                return "Winter Spell -キュレーターズ・ライブラリー-";
            case EnumController.Expansion.WildsUnknown:
                return "Wilds Unknown -未知なる彼方へ!-";
            case EnumController.Expansion.AttackOfTheVine:
                return "Attack of the Vine -ヴァインズ・アタック!-";
            case EnumController.Expansion.HyperiaCity:
                return "Hyperia City -ハイペリアシティ-";
            default:
                return "";
        }
    }

    public string ConvertToStringFromTitle(EnumController.Title paramater)
    {
        switch (paramater)
        {
            case EnumController.Title.Aladdin:
                return "アラジン";
            case EnumController.Title.AliceInWonderland:
                return "不思議の国のアリス";
            case EnumController.Title.AtlantisTheLostEmpire:
                return "アトランティス 失われた帝国";
            case EnumController.Title.Bambi:
                return "バンビ";
            case EnumController.Title.BeautyAndTheBeast:
                return "美女と野獣";
            case EnumController.Title.BigHero6:
                return "ベイマックス";
            case EnumController.Title.Bolt:
                return "ボルト";
            case EnumController.Title.Brave:
                return "メリダとおそろしの森";
            case EnumController.Title.BrotherBear:
                return "ブラザー・ベア";
            case EnumController.Title.Chipmunk:
                return "チップとデール";
            case EnumController.Title.Cinderella:
                return "シンデレラ";
            case EnumController.Title.Coco:
                return "リメンバー・ミー";
            case EnumController.Title.DarkwingDuck:
                return "ダックにおまかせ ダークウィング・ダック";
            case EnumController.Title.DuckTales:
                return "ダックテイル";
            case EnumController.Title.Dumbo:
                return "ダンボ";
            case EnumController.Title.Encanto:
                return "ミラベルと魔法だらけの家";
            case EnumController.Title.Fantasia:
                return "ファンタジア";
            case EnumController.Title.Frozen:
                return "アナと雪の女王";
            case EnumController.Title.Gargoyles:
                return "ガーゴイルズ";
            case EnumController.Title.Hercules:
                return "ヘラクレス";
            case EnumController.Title.TaleSpin:
                return "テイルスピン";
            case EnumController.Title.Tangled:
                return "塔の上のラプンツェル";
            case EnumController.Title.TheAdventuresOfIchabodAndMrToad:
                return "イカボードとトード氏";
            case EnumController.Title.TheAristocats:
                return "おしゃれキャット";
            case EnumController.Title.TheBlackCauldron:
                return "コルドロン";
            case EnumController.Title.TheEmperorsNewGroove:
                return "ラマになった王様";
            case EnumController.Title.TheFoxAndTheHound:
                return "きつねと猟犬";
            case EnumController.Title.TheGreatMouseDetective:
                return "オリビアちゃんの大冒険";
            case EnumController.Title.TheIncredibles:
                return "Mr.インクレディブル";
            case EnumController.Title.TheJungleBook:
                return "ジャングル・ブック";
            case EnumController.Title.TheLionKing:
                return "ライオンキング";
            case EnumController.Title.TheLittleMermaid:
                return "リトル・マーメイド";
            case EnumController.Title.ThePrincessAndTheFrog:
                return "プリンセスと魔法のキス";
            case EnumController.Title.TheRescuers:
                return "ビアンカの大冒険";
            case EnumController.Title.TheSwordInTheStone:
                return "王様の剣";
            case EnumController.Title.TheTaleOfAMouse:
                return "The Tale of a Mouse";
            case EnumController.Title.ToyStory:
                return "トイ・ストーリー";
            case EnumController.Title.TreasurePlanet:
                return "トレジャー・プラネット";
            case EnumController.Title.TurningRed:
                return "私ときどきレッサーパンダ";
            case EnumController.Title.LadyAndTheTramp:
                return "わんわん物語";
            case EnumController.Title.LiloAndStitch:
                return "リロ・アンド・スティッチ";
            case EnumController.Title.Lorcana:
                return "ロルカナ";
            case EnumController.Title.MickeyMouse:
                return "ミッキーマウス";
            case EnumController.Title.Moana:
                return "モアナと伝説の海";
            case EnumController.Title.MonstersInc:
                return "モンスターズインク";
            case EnumController.Title.Mulan:
                return "ムーラン";
            case EnumController.Title.OneHundredAndOneDalmatians:
                return "101匹わんちゃん";
            case EnumController.Title.OswaldTheLuckyRabbit:
                return "オズワルド・ザ・ラッキー・ラビット";
            case EnumController.Title.PeterPan:
                return "ピーターパン";
            case EnumController.Title.Pinocchio:
                return "ピノキオ";
            case EnumController.Title.Pocahontas:
                return "ポカホンタス";
            case EnumController.Title.RayaAndTheLastDragon:
                return "ラーヤと龍の王国";
            case EnumController.Title.RobinHood:
                return "ロビン・フッド";
            case EnumController.Title.SleepingBeauty:
                return "眠れる森の美女";
            case EnumController.Title.SnowWhiteAndTheSevenDwarfs:
                return "白雪姫";
            case EnumController.Title.Up:
                return "カールじいさんの空飛ぶ家";
            case EnumController.Title.WinnieThePooh:
                return "クマのプーさん";
            case EnumController.Title.WreckItRalph:
                return "シュガーラッシュ";
            case EnumController.Title.Zootopia:
                return "ズートピア";
            default:
                return "";
        }
    }

    public EnumController.Title ConvertToTitleFromString(string paramater)
    {
        switch (paramater)
        {
            case "アラジン":
                return EnumController.Title.Aladdin;
            case "不思議の国のアリス":
                return EnumController.Title.AliceInWonderland;
            case "アトランティス 失われた帝国":
                return EnumController.Title.AtlantisTheLostEmpire;
            case "バンビ":
                return EnumController.Title.Bambi;
            case "美女と野獣":
                return EnumController.Title.BeautyAndTheBeast;
            case "ベイマックス":
                return EnumController.Title.BigHero6;
            case "ボルト":
                return EnumController.Title.Bolt;
            case "メリダとおそろしの森":
                return EnumController.Title.Brave;
            case "ブラザー・ベア":
                return EnumController.Title.BrotherBear;
            case "チップとデール":
                return EnumController.Title.Chipmunk;
            case "シンデレラ":
                return EnumController.Title.Cinderella;
            case "リメンバー・ミー":
                return EnumController.Title.Coco;
            case "ダックにおまかせ ダークウィング・ダック":
                return EnumController.Title.DarkwingDuck;
            case "ダックテイル":
                return EnumController.Title.DuckTales;
            case "ダンボ":
                return EnumController.Title.Dumbo;
            case "ミラベルと魔法だらけの家":
                return EnumController.Title.Encanto;
            case "ファンタジア":
                return EnumController.Title.Fantasia;
            case "アナと雪の女王":
                return EnumController.Title.Frozen;
            case "ガーゴイルズ":
                return EnumController.Title.Gargoyles;
            case "ヘラクレス":
                return EnumController.Title.Hercules;
            case "テイルスピン":
                return EnumController.Title.TaleSpin;
            case "塔の上のラプンツェル":
                return EnumController.Title.Tangled;
            case "イカボードとトード氏":
                return EnumController.Title.TheAdventuresOfIchabodAndMrToad;
            case "おしゃれキャット":
                return EnumController.Title.TheAristocats;
            case "コルドロン":
                return EnumController.Title.TheBlackCauldron;
            case "ラマになった王様":
                return EnumController.Title.TheEmperorsNewGroove;
            case "きつねと猟犬":
                return EnumController.Title.TheFoxAndTheHound;
            case "オリビアちゃんの大冒険":
                return EnumController.Title.TheGreatMouseDetective;
            case "Mr.インクレディブル":
                return EnumController.Title.TheIncredibles;
            case "ジャングル・ブック":
                return EnumController.Title.TheJungleBook;
            case "ライオンキング":
                return EnumController.Title.TheLionKing;
            case "リトル・マーメイド":
                return EnumController.Title.TheLittleMermaid;
            case "プリンセスと魔法のキス":
                return EnumController.Title.ThePrincessAndTheFrog;
            case "ビアンカの大冒険":
                return EnumController.Title.TheRescuers;
            case "王様の剣":
                return EnumController.Title.TheSwordInTheStone;
            case "The Tale of a Mouse":
                return EnumController.Title.TheTaleOfAMouse;
            case "トイ・ストーリー":
                return EnumController.Title.ToyStory;
            case "トレジャー・プラネット":
                return EnumController.Title.TreasurePlanet;
            case "私ときどきレッサーパンダ":
                return EnumController.Title.TurningRed;
            case "わんわん物語":
                return EnumController.Title.LadyAndTheTramp;
            case "リロ・アンド・スティッチ":
                return EnumController.Title.LiloAndStitch;
            case "ロルカナ":
                return EnumController.Title.Lorcana;
            case "ミッキーマウス":
                return EnumController.Title.MickeyMouse;
            case "モアナと伝説の海":
                return EnumController.Title.Moana;
            case "モンスターズインク":
                return EnumController.Title.MonstersInc;
            case "ムーラン":
                return EnumController.Title.Mulan;
            case "101匹わんちゃん":
                return EnumController.Title.OneHundredAndOneDalmatians;
            case "オズワルド・ザ・ラッキー・ラビット":
                return EnumController.Title.OswaldTheLuckyRabbit;
            case "ピーターパン":
                return EnumController.Title.PeterPan;
            case "ピノキオ":
                return EnumController.Title.Pinocchio;
            case "ポカホンタス":
                return EnumController.Title.Pocahontas;
            case "ラーヤと龍の王国":
                return EnumController.Title.RayaAndTheLastDragon;
            case "ロビン・フッド":
                return EnumController.Title.RobinHood;
            case "眠れる森の美女":
                return EnumController.Title.SleepingBeauty;
            case "白雪姫":
                return EnumController.Title.SnowWhiteAndTheSevenDwarfs;
            case "カールじいさんの空飛ぶ家":
                return EnumController.Title.Up;
            case "クマのプーさん":
                return EnumController.Title.WinnieThePooh;
            case "シュガーラッシュ":
                return EnumController.Title.WreckItRalph;
            case "ズートピア":
                return EnumController.Title.Zootopia;
            default:
                return EnumController.Title.None;
        }
    }

    public string EditClass(CardInfo m_CardInfo)
    {
        string temp = "";
        List<EnumController.Class> paramater = m_CardInfo.GetClassList();

        switch (m_CardInfo.GetType())
        {
            case EnumController.Type.Song:
                temp = "アクション・歌";
                return temp;
            case EnumController.Type.Action:
                temp = "アクション";
                return temp;
            case EnumController.Type.Item:
                temp = "アイテム";
                for (int i = 0; i < paramater.Count; i++)
                {
                    temp += ", ";
                    temp += ConvertToStringFromClass(paramater[i]);
                }
                return temp;
            case EnumController.Type.Location:
                temp = "ロケーション";
                for (int i = 0; i < paramater.Count; i++)
                {
                    temp += ", ";
                    temp += ConvertToStringFromClass(paramater[i]);
                }
                return temp;
            default:
                for (int i = 0; i < paramater.Count; i++)
                {
                    if (i > 0)
                    {
                        temp += ", ";
                    }
                    temp += ConvertToStringFromClass(paramater[i]);
                }
                return temp;
        }
    }

    public string GetSecureDataPath()
    {
        try
        {
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var getFilesDir = currentActivity.Call<AndroidJavaObject>("getFilesDir"))
            {
                string secureDataPathForAndroid = getFilesDir.Call<string>("getCanonicalPath");
                return secureDataPathForAndroid;
            }
        }
        catch (Exception e)
        {
            Debug.Log(e);
        }

        // TODO: 本来は各プラットフォームに対応した処理が必要
        //return Application.persistentDataPath;
        return "";
    }

    public string ConvertToUTF8FromString(string s)
    {
        byte[] array = System.Text.Encoding.UTF8.GetBytes(s);

        string return_s = "";
        for (int i = 0; i < array.Length; i++)
        {
            return_s += array[i].ToString();
        }

        return return_s;
    }

    public CardInfo ConvertToCardInfoFromString(string paramater)
    {
        switch (paramater)
        {
            case "001_JA_01":
                return new CardInfo_001_JA_01();
            case "002_JA_01":
                return new CardInfo_002_JA_01();
            case "003_JA_01":
                return new CardInfo_003_JA_01();
            case "004_JA_01":
                return new CardInfo_004_JA_01();
            case "005_JA_01":
                return new CardInfo_005_JA_01();
            case "006_JA_01":
                return new CardInfo_006_JA_01();
            case "007_JA_01":
                return new CardInfo_007_JA_01();
            case "008_JA_01":
                return new CardInfo_008_JA_01();
            case "009_JA_01":
                return new CardInfo_009_JA_01();
            case "010_JA_01":
                return new CardInfo_010_JA_01();
            case "011_JA_01":
                return new CardInfo_011_JA_01();
            case "012_JA_01":
                return new CardInfo_012_JA_01();
            case "013_JA_01":
                return new CardInfo_013_JA_01();
            case "014_JA_01":
                return new CardInfo_014_JA_01();
            case "015_JA_01":
                return new CardInfo_015_JA_01();
            case "016_JA_01":
                return new CardInfo_016_JA_01();
            case "017_JA_01":
                return new CardInfo_017_JA_01();
            case "018_JA_01":
                return new CardInfo_018_JA_01();
            case "019_JA_01":
                return new CardInfo_019_JA_01();
            case "020_JA_01":
                return new CardInfo_020_JA_01();
            case "021_JA_01":
                return new CardInfo_021_JA_01();
            case "022_JA_01":
                return new CardInfo_022_JA_01();
            case "023_JA_01":
                return new CardInfo_023_JA_01();
            case "024_JA_01":
                return new CardInfo_024_JA_01();
            case "025_JA_01":
                return new CardInfo_025_JA_01();
            case "026_JA_01":
                return new CardInfo_026_JA_01();
            case "027_JA_01":
                return new CardInfo_027_JA_01();
            case "028_JA_01":
                return new CardInfo_028_JA_01();
            case "029_JA_01":
                return new CardInfo_029_JA_01();
            case "030_JA_01":
                return new CardInfo_030_JA_01();
            case "031_JA_01":
                return new CardInfo_031_JA_01();
            case "032_JA_01":
                return new CardInfo_032_JA_01();
            case "033_JA_01":
                return new CardInfo_033_JA_01();
            case "034_JA_01":
                return new CardInfo_034_JA_01();
            case "035_JA_01":
                return new CardInfo_035_JA_01();
            case "036_JA_01":
                return new CardInfo_036_JA_01();
            case "037_JA_01":
                return new CardInfo_037_JA_01();
            case "038_JA_01":
                return new CardInfo_038_JA_01();
            case "039_JA_01":
                return new CardInfo_039_JA_01();
            case "040_JA_01":
                return new CardInfo_040_JA_01();
            case "041_JA_01":
                return new CardInfo_041_JA_01();
            case "042_JA_01":
                return new CardInfo_042_JA_01();
            case "043_JA_01":
                return new CardInfo_043_JA_01();
            case "044_JA_01":
                return new CardInfo_044_JA_01();
            case "045_JA_01":
                return new CardInfo_045_JA_01();
            case "046_JA_01":
                return new CardInfo_046_JA_01();
            case "047_JA_01":
                return new CardInfo_047_JA_01();
            case "048_JA_01":
                return new CardInfo_048_JA_01();
            case "049_JA_01":
                return new CardInfo_049_JA_01();
            case "050_JA_01":
                return new CardInfo_050_JA_01();
            case "051_JA_01":
                return new CardInfo_051_JA_01();
            case "052_JA_01":
                return new CardInfo_052_JA_01();
            case "053_JA_01":
                return new CardInfo_053_JA_01();
            case "054_JA_01":
                return new CardInfo_054_JA_01();
            case "055_JA_01":
                return new CardInfo_055_JA_01();
            case "056_JA_01":
                return new CardInfo_056_JA_01();
            case "057_JA_01":
                return new CardInfo_057_JA_01();
            case "058_JA_01":
                return new CardInfo_058_JA_01();
            case "059_JA_01":
                return new CardInfo_059_JA_01();
            case "060_JA_01":
                return new CardInfo_060_JA_01();
            case "061_JA_01":
                return new CardInfo_061_JA_01();
            case "062_JA_01":
                return new CardInfo_062_JA_01();
            case "063_JA_01":
                return new CardInfo_063_JA_01();
            case "064_JA_01":
                return new CardInfo_064_JA_01();
            case "065_JA_01":
                return new CardInfo_065_JA_01();
            case "066_JA_01":
                return new CardInfo_066_JA_01();
            case "067_JA_01":
                return new CardInfo_067_JA_01();
            case "068_JA_01":
                return new CardInfo_068_JA_01();
            case "069_JA_01":
                return new CardInfo_069_JA_01();
            case "070_JA_01":
                return new CardInfo_070_JA_01();
            case "071_JA_01":
                return new CardInfo_071_JA_01();
            case "072_JA_01":
                return new CardInfo_072_JA_01();
            case "073_JA_01":
                return new CardInfo_073_JA_01();
            case "074_JA_01":
                return new CardInfo_074_JA_01();
            case "075_JA_01":
                return new CardInfo_075_JA_01();
            case "076_JA_01":
                return new CardInfo_076_JA_01();
            case "077_JA_01":
                return new CardInfo_077_JA_01();
            case "078_JA_01":
                return new CardInfo_078_JA_01();
            case "079_JA_01":
                return new CardInfo_079_JA_01();
            case "080_JA_01":
                return new CardInfo_080_JA_01();
            case "081_JA_01":
                return new CardInfo_081_JA_01();
            case "082_JA_01":
                return new CardInfo_082_JA_01();
            case "083_JA_01":
                return new CardInfo_083_JA_01();
            case "084_JA_01":
                return new CardInfo_084_JA_01();
            case "085_JA_01":
                return new CardInfo_085_JA_01();
            case "086_JA_01":
                return new CardInfo_086_JA_01();
            case "087_JA_01":
                return new CardInfo_087_JA_01();
            case "088_JA_01":
                return new CardInfo_088_JA_01();
            case "089_JA_01":
                return new CardInfo_089_JA_01();
            case "090_JA_01":
                return new CardInfo_090_JA_01();
            case "091_JA_01":
                return new CardInfo_091_JA_01();
            case "092_JA_01":
                return new CardInfo_092_JA_01();
            case "093_JA_01":
                return new CardInfo_093_JA_01();
            case "094_JA_01":
                return new CardInfo_094_JA_01();
            case "095_JA_01":
                return new CardInfo_095_JA_01();
            case "096_JA_01":
                return new CardInfo_096_JA_01();
            case "097_JA_01":
                return new CardInfo_097_JA_01();
            case "098_JA_01":
                return new CardInfo_098_JA_01();
            case "099_JA_01":
                return new CardInfo_099_JA_01();
            case "100_JA_01":
                return new CardInfo_100_JA_01();
            case "101_JA_01":
                return new CardInfo_101_JA_01();
            case "102_JA_01":
                return new CardInfo_102_JA_01();
            case "103_JA_01":
                return new CardInfo_103_JA_01();
            case "104_JA_01":
                return new CardInfo_104_JA_01();
            case "105_JA_01":
                return new CardInfo_105_JA_01();
            case "106_JA_01":
                return new CardInfo_106_JA_01();
            case "107_JA_01":
                return new CardInfo_107_JA_01();
            case "108_JA_01":
                return new CardInfo_108_JA_01();
            case "109_JA_01":
                return new CardInfo_109_JA_01();
            case "110_JA_01":
                return new CardInfo_110_JA_01();
            case "111_JA_01":
                return new CardInfo_111_JA_01();
            case "112_JA_01":
                return new CardInfo_112_JA_01();
            case "113_JA_01":
                return new CardInfo_113_JA_01();
            case "114_JA_01":
                return new CardInfo_114_JA_01();
            case "115_JA_01":
                return new CardInfo_115_JA_01();
            case "116_JA_01":
                return new CardInfo_116_JA_01();
            case "117_JA_01":
                return new CardInfo_117_JA_01();
            case "118_JA_01":
                return new CardInfo_118_JA_01();
            case "119_JA_01":
                return new CardInfo_119_JA_01();
            case "120_JA_01":
                return new CardInfo_120_JA_01();
            case "121_JA_01":
                return new CardInfo_121_JA_01();
            case "122_JA_01":
                return new CardInfo_122_JA_01();
            case "123_JA_01":
                return new CardInfo_123_JA_01();
            case "124_JA_01":
                return new CardInfo_124_JA_01();
            case "125_JA_01":
                return new CardInfo_125_JA_01();
            case "126_JA_01":
                return new CardInfo_126_JA_01();
            case "127_JA_01":
                return new CardInfo_127_JA_01();
            case "128_JA_01":
                return new CardInfo_128_JA_01();
            case "129_JA_01":
                return new CardInfo_129_JA_01();
            case "130_JA_01":
                return new CardInfo_130_JA_01();
            case "131_JA_01":
                return new CardInfo_131_JA_01();
            case "132_JA_01":
                return new CardInfo_132_JA_01();
            case "133_JA_01":
                return new CardInfo_133_JA_01();
            case "134_JA_01":
                return new CardInfo_134_JA_01();
            case "135_JA_01":
                return new CardInfo_135_JA_01();
            case "136_JA_01":
                return new CardInfo_136_JA_01();
            case "137_JA_01":
                return new CardInfo_137_JA_01();
            case "138_JA_01":
                return new CardInfo_138_JA_01();
            case "139_JA_01":
                return new CardInfo_139_JA_01();
            case "140_JA_01":
                return new CardInfo_140_JA_01();
            case "141_JA_01":
                return new CardInfo_141_JA_01();
            case "142_JA_01":
                return new CardInfo_142_JA_01();
            case "143_JA_01":
                return new CardInfo_143_JA_01();
            case "144_JA_01":
                return new CardInfo_144_JA_01();
            case "145_JA_01":
                return new CardInfo_145_JA_01();
            case "146_JA_01":
                return new CardInfo_146_JA_01();
            case "147_JA_01":
                return new CardInfo_147_JA_01();
            case "148_JA_01":
                return new CardInfo_148_JA_01();
            case "149_JA_01":
                return new CardInfo_149_JA_01();
            case "150_JA_01":
                return new CardInfo_150_JA_01();
            case "151_JA_01":
                return new CardInfo_151_JA_01();
            case "152_JA_01":
                return new CardInfo_152_JA_01();
            case "153_JA_01":
                return new CardInfo_153_JA_01();
            case "154_JA_01":
                return new CardInfo_154_JA_01();
            case "155_JA_01":
                return new CardInfo_155_JA_01();
            case "156_JA_01":
                return new CardInfo_156_JA_01();
            case "157_JA_01":
                return new CardInfo_157_JA_01();
            case "158_JA_01":
                return new CardInfo_158_JA_01();
            case "159_JA_01":
                return new CardInfo_159_JA_01();
            case "160_JA_01":
                return new CardInfo_160_JA_01();
            case "161_JA_01":
                return new CardInfo_161_JA_01();
            case "162_JA_01":
                return new CardInfo_162_JA_01();
            case "163_JA_01":
                return new CardInfo_163_JA_01();
            case "164_JA_01":
                return new CardInfo_164_JA_01();
            case "165_JA_01":
                return new CardInfo_165_JA_01();
            case "166_JA_01":
                return new CardInfo_166_JA_01();
            case "167_JA_01":
                return new CardInfo_167_JA_01();
            case "168_JA_01":
                return new CardInfo_168_JA_01();
            case "169_JA_01":
                return new CardInfo_169_JA_01();
            case "170_JA_01":
                return new CardInfo_170_JA_01();
            case "171_JA_01":
                return new CardInfo_171_JA_01();
            case "172_JA_01":
                return new CardInfo_172_JA_01();
            case "173_JA_01":
                return new CardInfo_173_JA_01();
            case "174_JA_01":
                return new CardInfo_174_JA_01();
            case "175_JA_01":
                return new CardInfo_175_JA_01();
            case "176_JA_01":
                return new CardInfo_176_JA_01();
            case "177_JA_01":
                return new CardInfo_177_JA_01();
            case "178_JA_01":
                return new CardInfo_178_JA_01();
            case "179_JA_01":
                return new CardInfo_179_JA_01();
            case "180_JA_01":
                return new CardInfo_180_JA_01();
            case "181_JA_01":
                return new CardInfo_181_JA_01();
            case "182_JA_01":
                return new CardInfo_182_JA_01();
            case "183_JA_01":
                return new CardInfo_183_JA_01();
            case "184_JA_01":
                return new CardInfo_184_JA_01();
            case "185_JA_01":
                return new CardInfo_185_JA_01();
            case "186_JA_01":
                return new CardInfo_186_JA_01();
            case "187_JA_01":
                return new CardInfo_187_JA_01();
            case "188_JA_01":
                return new CardInfo_188_JA_01();
            case "189_JA_01":
                return new CardInfo_189_JA_01();
            case "190_JA_01":
                return new CardInfo_190_JA_01();
            case "191_JA_01":
                return new CardInfo_191_JA_01();
            case "192_JA_01":
                return new CardInfo_192_JA_01();
            case "193_JA_01":
                return new CardInfo_193_JA_01();
            case "194_JA_01":
                return new CardInfo_194_JA_01();
            case "195_JA_01":
                return new CardInfo_195_JA_01();
            case "196_JA_01":
                return new CardInfo_196_JA_01();
            case "197_JA_01":
                return new CardInfo_197_JA_01();
            case "198_JA_01":
                return new CardInfo_198_JA_01();
            case "199_JA_01":
                return new CardInfo_199_JA_01();
            case "200_JA_01":
                return new CardInfo_200_JA_01();
            case "201_JA_01":
                return new CardInfo_201_JA_01();
            case "202_JA_01":
                return new CardInfo_202_JA_01();
            case "203_JA_01":
                return new CardInfo_203_JA_01();
            case "204_JA_01":
                return new CardInfo_204_JA_01();
            case "205_JA_01":
                return new CardInfo_205_JA_01();
            case "206_JA_01":
                return new CardInfo_206_JA_01();
            case "207_JA_01":
                return new CardInfo_207_JA_01();
            case "208_JA_01":
                return new CardInfo_208_JA_01();
            case "209_JA_01":
                return new CardInfo_209_JA_01();
            case "210_JA_01":
                return new CardInfo_210_JA_01();
            case "211_JA_01":
                return new CardInfo_211_JA_01();
            case "212_JA_01":
                return new CardInfo_212_JA_01();
            case "213_JA_01":
                return new CardInfo_213_JA_01();
            case "214_JA_01":
                return new CardInfo_214_JA_01();
            case "215_JA_01":
                return new CardInfo_215_JA_01();
            case "216_JA_01":
                return new CardInfo_216_JA_01();
        }

        switch (paramater)
        {
            case "001_JA_02":
                return new CardInfo_001_JA_02();
            case "002_JA_02":
                return new CardInfo_002_JA_02();
            case "003_JA_02":
                return new CardInfo_003_JA_02();
            case "004_JA_02":
                return new CardInfo_004_JA_02();
            case "005_JA_02":
                return new CardInfo_005_JA_02();
            case "006_JA_02":
                return new CardInfo_006_JA_02();
            case "007_JA_02":
                return new CardInfo_007_JA_02();
            case "008_JA_02":
                return new CardInfo_008_JA_02();
            case "009_JA_02":
                return new CardInfo_009_JA_02();
            case "010_JA_02":
                return new CardInfo_010_JA_02();
            case "011_JA_02":
                return new CardInfo_011_JA_02();
            case "012_JA_02":
                return new CardInfo_012_JA_02();
            case "013_JA_02":
                return new CardInfo_013_JA_02();
            case "014_JA_02":
                return new CardInfo_014_JA_02();
            case "015_JA_02":
                return new CardInfo_015_JA_02();
            case "016_JA_02":
                return new CardInfo_016_JA_02();
            case "017_JA_02":
                return new CardInfo_017_JA_02();
            case "018_JA_02":
                return new CardInfo_018_JA_02();
            case "019_JA_02":
                return new CardInfo_019_JA_02();
            case "020_JA_02":
                return new CardInfo_020_JA_02();
            case "021_JA_02":
                return new CardInfo_021_JA_02();
            case "022_JA_02":
                return new CardInfo_022_JA_02();
            case "023_JA_02":
                return new CardInfo_023_JA_02();
            case "024_JA_02":
                return new CardInfo_024_JA_02();
            case "025_JA_02":
                return new CardInfo_025_JA_02();
            case "026_JA_02":
                return new CardInfo_026_JA_02();
            case "027_JA_02":
                return new CardInfo_027_JA_02();
            case "028_JA_02":
                return new CardInfo_028_JA_02();
            case "029_JA_02":
                return new CardInfo_029_JA_02();
            case "030_JA_02":
                return new CardInfo_030_JA_02();
            case "031_JA_02":
                return new CardInfo_031_JA_02();
            case "032_JA_02":
                return new CardInfo_032_JA_02();
            case "033_JA_02":
                return new CardInfo_033_JA_02();
            case "034_JA_02":
                return new CardInfo_034_JA_02();
            case "035_JA_02":
                return new CardInfo_035_JA_02();
            case "036_JA_02":
                return new CardInfo_036_JA_02();
            case "037_JA_02":
                return new CardInfo_037_JA_02();
            case "038_JA_02":
                return new CardInfo_038_JA_02();
            case "039_JA_02":
                return new CardInfo_039_JA_02();
            case "040_JA_02":
                return new CardInfo_040_JA_02();
            case "041_JA_02":
                return new CardInfo_041_JA_02();
            case "042_JA_02":
                return new CardInfo_042_JA_02();
            case "043_JA_02":
                return new CardInfo_043_JA_02();
            case "044_JA_02":
                return new CardInfo_044_JA_02();
            case "045_JA_02":
                return new CardInfo_045_JA_02();
            case "046_JA_02":
                return new CardInfo_046_JA_02();
            case "047_JA_02":
                return new CardInfo_047_JA_02();
            case "048_JA_02":
                return new CardInfo_048_JA_02();
            case "049_JA_02":
                return new CardInfo_049_JA_02();
            case "050_JA_02":
                return new CardInfo_050_JA_02();
            case "051_JA_02":
                return new CardInfo_051_JA_02();
            case "052_JA_02":
                return new CardInfo_052_JA_02();
            case "053_JA_02":
                return new CardInfo_053_JA_02();
            case "054_JA_02":
                return new CardInfo_054_JA_02();
            case "055_JA_02":
                return new CardInfo_055_JA_02();
            case "056_JA_02":
                return new CardInfo_056_JA_02();
            case "057_JA_02":
                return new CardInfo_057_JA_02();
            case "058_JA_02":
                return new CardInfo_058_JA_02();
            case "059_JA_02":
                return new CardInfo_059_JA_02();
            case "060_JA_02":
                return new CardInfo_060_JA_02();
            case "061_JA_02":
                return new CardInfo_061_JA_02();
            case "062_JA_02":
                return new CardInfo_062_JA_02();
            case "063_JA_02":
                return new CardInfo_063_JA_02();
            case "064_JA_02":
                return new CardInfo_064_JA_02();
            case "065_JA_02":
                return new CardInfo_065_JA_02();
            case "066_JA_02":
                return new CardInfo_066_JA_02();
            case "067_JA_02":
                return new CardInfo_067_JA_02();
            case "068_JA_02":
                return new CardInfo_068_JA_02();
            case "069_JA_02":
                return new CardInfo_069_JA_02();
            case "070_JA_02":
                return new CardInfo_070_JA_02();
            case "071_JA_02":
                return new CardInfo_071_JA_02();
            case "072_JA_02":
                return new CardInfo_072_JA_02();
            case "073_JA_02":
                return new CardInfo_073_JA_02();
            case "074_JA_02":
                return new CardInfo_074_JA_02();
            case "075_JA_02":
                return new CardInfo_075_JA_02();
            case "076_JA_02":
                return new CardInfo_076_JA_02();
            case "077_JA_02":
                return new CardInfo_077_JA_02();
            case "078_JA_02":
                return new CardInfo_078_JA_02();
            case "079_JA_02":
                return new CardInfo_079_JA_02();
            case "080_JA_02":
                return new CardInfo_080_JA_02();
            case "081_JA_02":
                return new CardInfo_081_JA_02();
            case "082_JA_02":
                return new CardInfo_082_JA_02();
            case "083_JA_02":
                return new CardInfo_083_JA_02();
            case "084_JA_02":
                return new CardInfo_084_JA_02();
            case "085_JA_02":
                return new CardInfo_085_JA_02();
            case "086_JA_02":
                return new CardInfo_086_JA_02();
            case "087_JA_02":
                return new CardInfo_087_JA_02();
            case "088_JA_02":
                return new CardInfo_088_JA_02();
            case "089_JA_02":
                return new CardInfo_089_JA_02();
            case "090_JA_02":
                return new CardInfo_090_JA_02();
            case "091_JA_02":
                return new CardInfo_091_JA_02();
            case "092_JA_02":
                return new CardInfo_092_JA_02();
            case "093_JA_02":
                return new CardInfo_093_JA_02();
            case "094_JA_02":
                return new CardInfo_094_JA_02();
            case "095_JA_02":
                return new CardInfo_095_JA_02();
            case "096_JA_02":
                return new CardInfo_096_JA_02();
            case "097_JA_02":
                return new CardInfo_097_JA_02();
            case "098_JA_02":
                return new CardInfo_098_JA_02();
            case "099_JA_02":
                return new CardInfo_099_JA_02();
            case "100_JA_02":
                return new CardInfo_100_JA_02();
            case "101_JA_02":
                return new CardInfo_101_JA_02();
            case "102_JA_02":
                return new CardInfo_102_JA_02();
            case "103_JA_02":
                return new CardInfo_103_JA_02();
            case "104_JA_02":
                return new CardInfo_104_JA_02();
            case "105_JA_02":
                return new CardInfo_105_JA_02();
            case "106_JA_02":
                return new CardInfo_106_JA_02();
            case "107_JA_02":
                return new CardInfo_107_JA_02();
            case "108_JA_02":
                return new CardInfo_108_JA_02();
            case "109_JA_02":
                return new CardInfo_109_JA_02();
            case "110_JA_02":
                return new CardInfo_110_JA_02();
            case "111_JA_02":
                return new CardInfo_111_JA_02();
            case "112_JA_02":
                return new CardInfo_112_JA_02();
            case "113_JA_02":
                return new CardInfo_113_JA_02();
            case "114_JA_02":
                return new CardInfo_114_JA_02();
            case "115_JA_02":
                return new CardInfo_115_JA_02();
            case "116_JA_02":
                return new CardInfo_116_JA_02();
            case "117_JA_02":
                return new CardInfo_117_JA_02();
            case "118_JA_02":
                return new CardInfo_118_JA_02();
            case "119_JA_02":
                return new CardInfo_119_JA_02();
            case "120_JA_02":
                return new CardInfo_120_JA_02();
            case "121_JA_02":
                return new CardInfo_121_JA_02();
            case "122_JA_02":
                return new CardInfo_122_JA_02();
            case "123_JA_02":
                return new CardInfo_123_JA_02();
            case "124_JA_02":
                return new CardInfo_124_JA_02();
            case "125_JA_02":
                return new CardInfo_125_JA_02();
            case "126_JA_02":
                return new CardInfo_126_JA_02();
            case "127_JA_02":
                return new CardInfo_127_JA_02();
            case "128_JA_02":
                return new CardInfo_128_JA_02();
            case "129_JA_02":
                return new CardInfo_129_JA_02();
            case "130_JA_02":
                return new CardInfo_130_JA_02();
            case "131_JA_02":
                return new CardInfo_131_JA_02();
            case "132_JA_02":
                return new CardInfo_132_JA_02();
            case "133_JA_02":
                return new CardInfo_133_JA_02();
            case "134_JA_02":
                return new CardInfo_134_JA_02();
            case "135_JA_02":
                return new CardInfo_135_JA_02();
            case "136_JA_02":
                return new CardInfo_136_JA_02();
            case "137_JA_02":
                return new CardInfo_137_JA_02();
            case "138_JA_02":
                return new CardInfo_138_JA_02();
            case "139_JA_02":
                return new CardInfo_139_JA_02();
            case "140_JA_02":
                return new CardInfo_140_JA_02();
            case "141_JA_02":
                return new CardInfo_141_JA_02();
            case "142_JA_02":
                return new CardInfo_142_JA_02();
            case "143_JA_02":
                return new CardInfo_143_JA_02();
            case "144_JA_02":
                return new CardInfo_144_JA_02();
            case "145_JA_02":
                return new CardInfo_145_JA_02();
            case "146_JA_02":
                return new CardInfo_146_JA_02();
            case "147_JA_02":
                return new CardInfo_147_JA_02();
            case "148_JA_02":
                return new CardInfo_148_JA_02();
            case "149_JA_02":
                return new CardInfo_149_JA_02();
            case "150_JA_02":
                return new CardInfo_150_JA_02();
            case "151_JA_02":
                return new CardInfo_151_JA_02();
            case "152_JA_02":
                return new CardInfo_152_JA_02();
            case "153_JA_02":
                return new CardInfo_153_JA_02();
            case "154_JA_02":
                return new CardInfo_154_JA_02();
            case "155_JA_02":
                return new CardInfo_155_JA_02();
            case "156_JA_02":
                return new CardInfo_156_JA_02();
            case "157_JA_02":
                return new CardInfo_157_JA_02();
            case "158_JA_02":
                return new CardInfo_158_JA_02();
            case "159_JA_02":
                return new CardInfo_159_JA_02();
            case "160_JA_02":
                return new CardInfo_160_JA_02();
            case "161_JA_02":
                return new CardInfo_161_JA_02();
            case "162_JA_02":
                return new CardInfo_162_JA_02();
            case "163_JA_02":
                return new CardInfo_163_JA_02();
            case "164_JA_02":
                return new CardInfo_164_JA_02();
            case "165_JA_02":
                return new CardInfo_165_JA_02();
            case "166_JA_02":
                return new CardInfo_166_JA_02();
            case "167_JA_02":
                return new CardInfo_167_JA_02();
            case "168_JA_02":
                return new CardInfo_168_JA_02();
            case "169_JA_02":
                return new CardInfo_169_JA_02();
            case "170_JA_02":
                return new CardInfo_170_JA_02();
            case "171_JA_02":
                return new CardInfo_171_JA_02();
            case "172_JA_02":
                return new CardInfo_172_JA_02();
            case "173_JA_02":
                return new CardInfo_173_JA_02();
            case "174_JA_02":
                return new CardInfo_174_JA_02();
            case "175_JA_02":
                return new CardInfo_175_JA_02();
            case "176_JA_02":
                return new CardInfo_176_JA_02();
            case "177_JA_02":
                return new CardInfo_177_JA_02();
            case "178_JA_02":
                return new CardInfo_178_JA_02();
            case "179_JA_02":
                return new CardInfo_179_JA_02();
            case "180_JA_02":
                return new CardInfo_180_JA_02();
            case "181_JA_02":
                return new CardInfo_181_JA_02();
            case "182_JA_02":
                return new CardInfo_182_JA_02();
            case "183_JA_02":
                return new CardInfo_183_JA_02();
            case "184_JA_02":
                return new CardInfo_184_JA_02();
            case "185_JA_02":
                return new CardInfo_185_JA_02();
            case "186_JA_02":
                return new CardInfo_186_JA_02();
            case "187_JA_02":
                return new CardInfo_187_JA_02();
            case "188_JA_02":
                return new CardInfo_188_JA_02();
            case "189_JA_02":
                return new CardInfo_189_JA_02();
            case "190_JA_02":
                return new CardInfo_190_JA_02();
            case "191_JA_02":
                return new CardInfo_191_JA_02();
            case "192_JA_02":
                return new CardInfo_192_JA_02();
            case "193_JA_02":
                return new CardInfo_193_JA_02();
            case "194_JA_02":
                return new CardInfo_194_JA_02();
            case "195_JA_02":
                return new CardInfo_195_JA_02();
            case "196_JA_02":
                return new CardInfo_196_JA_02();
            case "197_JA_02":
                return new CardInfo_197_JA_02();
            case "198_JA_02":
                return new CardInfo_198_JA_02();
            case "199_JA_02":
                return new CardInfo_199_JA_02();
            case "200_JA_02":
                return new CardInfo_200_JA_02();
            case "201_JA_02":
                return new CardInfo_201_JA_02();
            case "202_JA_02":
                return new CardInfo_202_JA_02();
            case "203_JA_02":
                return new CardInfo_203_JA_02();
            case "204_JA_02":
                return new CardInfo_204_JA_02();
            case "205_JA_02":
                return new CardInfo_205_JA_02();
            case "206_JA_02":
                return new CardInfo_206_JA_02();
            case "207_JA_02":
                return new CardInfo_207_JA_02();
            case "208_JA_02":
                return new CardInfo_208_JA_02();
            case "209_JA_02":
                return new CardInfo_209_JA_02();
            case "210_JA_02":
                return new CardInfo_210_JA_02();
            case "211_JA_02":
                return new CardInfo_211_JA_02();
            case "212_JA_02":
                return new CardInfo_212_JA_02();
            case "213_JA_02":
                return new CardInfo_213_JA_02();
            case "214_JA_02":
                return new CardInfo_214_JA_02();
            case "215_JA_02":
                return new CardInfo_215_JA_02();
            case "216_JA_02":
                return new CardInfo_216_JA_02();
        }

        switch (paramater)
        {
            case "001_JA_03":
                return new CardInfo_001_JA_03();
            case "002_JA_03":
                return new CardInfo_002_JA_03();
            case "003_JA_03":
                return new CardInfo_003_JA_03();
            case "004_JA_03":
                return new CardInfo_004_JA_03();
            case "005_JA_03":
                return new CardInfo_005_JA_03();
            case "006_JA_03":
                return new CardInfo_006_JA_03();
            case "007_JA_03":
                return new CardInfo_007_JA_03();
            case "008_JA_03":
                return new CardInfo_008_JA_03();
            case "009_JA_03":
                return new CardInfo_009_JA_03();
            case "010_JA_03":
                return new CardInfo_010_JA_03();
            case "011_JA_03":
                return new CardInfo_011_JA_03();
            case "012_JA_03":
                return new CardInfo_012_JA_03();
            case "013_JA_03":
                return new CardInfo_013_JA_03();
            case "014_JA_03":
                return new CardInfo_014_JA_03();
            case "015_JA_03":
                return new CardInfo_015_JA_03();
            case "016_JA_03":
                return new CardInfo_016_JA_03();
            case "017_JA_03":
                return new CardInfo_017_JA_03();
            case "018_JA_03":
                return new CardInfo_018_JA_03();
            case "019_JA_03":
                return new CardInfo_019_JA_03();
            case "020_JA_03":
                return new CardInfo_020_JA_03();
            case "021_JA_03":
                return new CardInfo_021_JA_03();
            case "022_JA_03":
                return new CardInfo_022_JA_03();
            case "023_JA_03":
                return new CardInfo_023_JA_03();
            case "024_JA_03":
                return new CardInfo_024_JA_03();
            case "025_JA_03":
                return new CardInfo_025_JA_03();
            case "026_JA_03":
                return new CardInfo_026_JA_03();
            case "027_JA_03":
                return new CardInfo_027_JA_03();
            case "028_JA_03":
                return new CardInfo_028_JA_03();
            case "029_JA_03":
                return new CardInfo_029_JA_03();
            case "030_JA_03":
                return new CardInfo_030_JA_03();
            case "031_JA_03":
                return new CardInfo_031_JA_03();
            case "032_JA_03":
                return new CardInfo_032_JA_03();
            case "033_JA_03":
                return new CardInfo_033_JA_03();
            case "034_JA_03":
                return new CardInfo_034_JA_03();
            case "035_JA_03":
                return new CardInfo_035_JA_03();
            case "036_JA_03":
                return new CardInfo_036_JA_03();
            case "037_JA_03":
                return new CardInfo_037_JA_03();
            case "038_JA_03":
                return new CardInfo_038_JA_03();
            case "039_JA_03":
                return new CardInfo_039_JA_03();
            case "040_JA_03":
                return new CardInfo_040_JA_03();
            case "041_JA_03":
                return new CardInfo_041_JA_03();
            case "042_JA_03":
                return new CardInfo_042_JA_03();
            case "043_JA_03":
                return new CardInfo_043_JA_03();
            case "044_JA_03":
                return new CardInfo_044_JA_03();
            case "045_JA_03":
                return new CardInfo_045_JA_03();
            case "046_JA_03":
                return new CardInfo_046_JA_03();
            case "047_JA_03":
                return new CardInfo_047_JA_03();
            case "048_JA_03":
                return new CardInfo_048_JA_03();
            case "049_JA_03":
                return new CardInfo_049_JA_03();
            case "050_JA_03":
                return new CardInfo_050_JA_03();
            case "051_JA_03":
                return new CardInfo_051_JA_03();
            case "052_JA_03":
                return new CardInfo_052_JA_03();
            case "053_JA_03":
                return new CardInfo_053_JA_03();
            case "054_JA_03":
                return new CardInfo_054_JA_03();
            case "055_JA_03":
                return new CardInfo_055_JA_03();
            case "056_JA_03":
                return new CardInfo_056_JA_03();
            case "057_JA_03":
                return new CardInfo_057_JA_03();
            case "058_JA_03":
                return new CardInfo_058_JA_03();
            case "059_JA_03":
                return new CardInfo_059_JA_03();
            case "060_JA_03":
                return new CardInfo_060_JA_03();
            case "061_JA_03":
                return new CardInfo_061_JA_03();
            case "062_JA_03":
                return new CardInfo_062_JA_03();
            case "063_JA_03":
                return new CardInfo_063_JA_03();
            case "064_JA_03":
                return new CardInfo_064_JA_03();
            case "065_JA_03":
                return new CardInfo_065_JA_03();
            case "066_JA_03":
                return new CardInfo_066_JA_03();
            case "067_JA_03":
                return new CardInfo_067_JA_03();
            case "068_JA_03":
                return new CardInfo_068_JA_03();
            case "069_JA_03":
                return new CardInfo_069_JA_03();
            case "070_JA_03":
                return new CardInfo_070_JA_03();
            case "071_JA_03":
                return new CardInfo_071_JA_03();
            case "072_JA_03":
                return new CardInfo_072_JA_03();
            case "073_JA_03":
                return new CardInfo_073_JA_03();
            case "074_JA_03":
                return new CardInfo_074_JA_03();
            case "075_JA_03":
                return new CardInfo_075_JA_03();
            case "076_JA_03":
                return new CardInfo_076_JA_03();
            case "077_JA_03":
                return new CardInfo_077_JA_03();
            case "078_JA_03":
                return new CardInfo_078_JA_03();
            case "079_JA_03":
                return new CardInfo_079_JA_03();
            case "080_JA_03":
                return new CardInfo_080_JA_03();
            case "081_JA_03":
                return new CardInfo_081_JA_03();
            case "082_JA_03":
                return new CardInfo_082_JA_03();
            case "083_JA_03":
                return new CardInfo_083_JA_03();
            case "084_JA_03":
                return new CardInfo_084_JA_03();
            case "085_JA_03":
                return new CardInfo_085_JA_03();
            case "086_JA_03":
                return new CardInfo_086_JA_03();
            case "087_JA_03":
                return new CardInfo_087_JA_03();
            case "088_JA_03":
                return new CardInfo_088_JA_03();
            case "089_JA_03":
                return new CardInfo_089_JA_03();
            case "090_JA_03":
                return new CardInfo_090_JA_03();
            case "091_JA_03":
                return new CardInfo_091_JA_03();
            case "092_JA_03":
                return new CardInfo_092_JA_03();
            case "093_JA_03":
                return new CardInfo_093_JA_03();
            case "094_JA_03":
                return new CardInfo_094_JA_03();
            case "095_JA_03":
                return new CardInfo_095_JA_03();
            case "096_JA_03":
                return new CardInfo_096_JA_03();
            case "097_JA_03":
                return new CardInfo_097_JA_03();
            case "098_JA_03":
                return new CardInfo_098_JA_03();
            case "099_JA_03":
                return new CardInfo_099_JA_03();
            case "100_JA_03":
                return new CardInfo_100_JA_03();
            case "101_JA_03":
                return new CardInfo_101_JA_03();
            case "102_JA_03":
                return new CardInfo_102_JA_03();
            case "103_JA_03":
                return new CardInfo_103_JA_03();
            case "104_JA_03":
                return new CardInfo_104_JA_03();
            case "105_JA_03":
                return new CardInfo_105_JA_03();
            case "106_JA_03":
                return new CardInfo_106_JA_03();
            case "107_JA_03":
                return new CardInfo_107_JA_03();
            case "108_JA_03":
                return new CardInfo_108_JA_03();
            case "109_JA_03":
                return new CardInfo_109_JA_03();
            case "110_JA_03":
                return new CardInfo_110_JA_03();
            case "111_JA_03":
                return new CardInfo_111_JA_03();
            case "112_JA_03":
                return new CardInfo_112_JA_03();
            case "113_JA_03":
                return new CardInfo_113_JA_03();
            case "114_JA_03":
                return new CardInfo_114_JA_03();
            case "115_JA_03":
                return new CardInfo_115_JA_03();
            case "116_JA_03":
                return new CardInfo_116_JA_03();
            case "117_JA_03":
                return new CardInfo_117_JA_03();
            case "118_JA_03":
                return new CardInfo_118_JA_03();
            case "119_JA_03":
                return new CardInfo_119_JA_03();
            case "120_JA_03":
                return new CardInfo_120_JA_03();
            case "121_JA_03":
                return new CardInfo_121_JA_03();
            case "122_JA_03":
                return new CardInfo_122_JA_03();
            case "123_JA_03":
                return new CardInfo_123_JA_03();
            case "124_JA_03":
                return new CardInfo_124_JA_03();
            case "125_JA_03":
                return new CardInfo_125_JA_03();
            case "126_JA_03":
                return new CardInfo_126_JA_03();
            case "127_JA_03":
                return new CardInfo_127_JA_03();
            case "128_JA_03":
                return new CardInfo_128_JA_03();
            case "129_JA_03":
                return new CardInfo_129_JA_03();
            case "130_JA_03":
                return new CardInfo_130_JA_03();
            case "131_JA_03":
                return new CardInfo_131_JA_03();
            case "132_JA_03":
                return new CardInfo_132_JA_03();
            case "133_JA_03":
                return new CardInfo_133_JA_03();
            case "134_JA_03":
                return new CardInfo_134_JA_03();
            case "135_JA_03":
                return new CardInfo_135_JA_03();
            case "136_JA_03":
                return new CardInfo_136_JA_03();
            case "137_JA_03":
                return new CardInfo_137_JA_03();
            case "138_JA_03":
                return new CardInfo_138_JA_03();
            case "139_JA_03":
                return new CardInfo_139_JA_03();
            case "140_JA_03":
                return new CardInfo_140_JA_03();
            case "141_JA_03":
                return new CardInfo_141_JA_03();
            case "142_JA_03":
                return new CardInfo_142_JA_03();
            case "143_JA_03":
                return new CardInfo_143_JA_03();
            case "144_JA_03":
                return new CardInfo_144_JA_03();
            case "145_JA_03":
                return new CardInfo_145_JA_03();
            case "146_JA_03":
                return new CardInfo_146_JA_03();
            case "147_JA_03":
                return new CardInfo_147_JA_03();
            case "148_JA_03":
                return new CardInfo_148_JA_03();
            case "149_JA_03":
                return new CardInfo_149_JA_03();
            case "150_JA_03":
                return new CardInfo_150_JA_03();
            case "151_JA_03":
                return new CardInfo_151_JA_03();
            case "152_JA_03":
                return new CardInfo_152_JA_03();
            case "153_JA_03":
                return new CardInfo_153_JA_03();
            case "154_JA_03":
                return new CardInfo_154_JA_03();
            case "155_JA_03":
                return new CardInfo_155_JA_03();
            case "156_JA_03":
                return new CardInfo_156_JA_03();
            case "157_JA_03":
                return new CardInfo_157_JA_03();
            case "158_JA_03":
                return new CardInfo_158_JA_03();
            case "159_JA_03":
                return new CardInfo_159_JA_03();
            case "160_JA_03":
                return new CardInfo_160_JA_03();
            case "161_JA_03":
                return new CardInfo_161_JA_03();
            case "162_JA_03":
                return new CardInfo_162_JA_03();
            case "163_JA_03":
                return new CardInfo_163_JA_03();
            case "164_JA_03":
                return new CardInfo_164_JA_03();
            case "165_JA_03":
                return new CardInfo_165_JA_03();
            case "166_JA_03":
                return new CardInfo_166_JA_03();
            case "167_JA_03":
                return new CardInfo_167_JA_03();
            case "168_JA_03":
                return new CardInfo_168_JA_03();
            case "169_JA_03":
                return new CardInfo_169_JA_03();
            case "170_JA_03":
                return new CardInfo_170_JA_03();
            case "171_JA_03":
                return new CardInfo_171_JA_03();
            case "172_JA_03":
                return new CardInfo_172_JA_03();
            case "173_JA_03":
                return new CardInfo_173_JA_03();
            case "174_JA_03":
                return new CardInfo_174_JA_03();
            case "175_JA_03":
                return new CardInfo_175_JA_03();
            case "176_JA_03":
                return new CardInfo_176_JA_03();
            case "177_JA_03":
                return new CardInfo_177_JA_03();
            case "178_JA_03":
                return new CardInfo_178_JA_03();
            case "179_JA_03":
                return new CardInfo_179_JA_03();
            case "180_JA_03":
                return new CardInfo_180_JA_03();
            case "181_JA_03":
                return new CardInfo_181_JA_03();
            case "182_JA_03":
                return new CardInfo_182_JA_03();
            case "183_JA_03":
                return new CardInfo_183_JA_03();
            case "184_JA_03":
                return new CardInfo_184_JA_03();
            case "185_JA_03":
                return new CardInfo_185_JA_03();
            case "186_JA_03":
                return new CardInfo_186_JA_03();
            case "187_JA_03":
                return new CardInfo_187_JA_03();
            case "188_JA_03":
                return new CardInfo_188_JA_03();
            case "189_JA_03":
                return new CardInfo_189_JA_03();
            case "190_JA_03":
                return new CardInfo_190_JA_03();
            case "191_JA_03":
                return new CardInfo_191_JA_03();
            case "192_JA_03":
                return new CardInfo_192_JA_03();
            case "193_JA_03":
                return new CardInfo_193_JA_03();
            case "194_JA_03":
                return new CardInfo_194_JA_03();
            case "195_JA_03":
                return new CardInfo_195_JA_03();
            case "196_JA_03":
                return new CardInfo_196_JA_03();
            case "197_JA_03":
                return new CardInfo_197_JA_03();
            case "198_JA_03":
                return new CardInfo_198_JA_03();
            case "199_JA_03":
                return new CardInfo_199_JA_03();
            case "200_JA_03":
                return new CardInfo_200_JA_03();
            case "201_JA_03":
                return new CardInfo_201_JA_03();
            case "202_JA_03":
                return new CardInfo_202_JA_03();
            case "203_JA_03":
                return new CardInfo_203_JA_03();
            case "204_JA_03":
                return new CardInfo_204_JA_03();
            case "205_JA_03":
                return new CardInfo_205_JA_03();
            case "206_JA_03":
                return new CardInfo_206_JA_03();
            case "207_JA_03":
                return new CardInfo_207_JA_03();
            case "208_JA_03":
                return new CardInfo_208_JA_03();
            case "209_JA_03":
                return new CardInfo_209_JA_03();
            case "210_JA_03":
                return new CardInfo_210_JA_03();
            case "211_JA_03":
                return new CardInfo_211_JA_03();
            case "212_JA_03":
                return new CardInfo_212_JA_03();
            case "213_JA_03":
                return new CardInfo_213_JA_03();
            case "214_JA_03":
                return new CardInfo_214_JA_03();
            case "215_JA_03":
                return new CardInfo_215_JA_03();
            case "216_JA_03":
                return new CardInfo_216_JA_03();
            case "217_JA_03":
                return new CardInfo_217_JA_03();
            case "218_JA_03":
                return new CardInfo_218_JA_03();
            case "219_JA_03":
                return new CardInfo_219_JA_03();
            case "220_JA_03":
                return new CardInfo_220_JA_03();
            case "221_JA_03":
                return new CardInfo_221_JA_03();
            case "222_JA_03":
                return new CardInfo_222_JA_03();
        }

        switch (paramater)
        {
            case "001_JA_04":
                return new CardInfo_001_JA_04();
            case "002_JA_04":
                return new CardInfo_002_JA_04();
            case "003_JA_04":
                return new CardInfo_003_JA_04();
            case "004_JA_04":
                return new CardInfo_004_JA_04();
            case "005_JA_04":
                return new CardInfo_005_JA_04();
            case "006_JA_04":
                return new CardInfo_006_JA_04();
            case "007_JA_04":
                return new CardInfo_007_JA_04();
            case "008_JA_04":
                return new CardInfo_008_JA_04();
            case "009_JA_04":
                return new CardInfo_009_JA_04();
            case "010_JA_04":
                return new CardInfo_010_JA_04();
            case "011_JA_04":
                return new CardInfo_011_JA_04();
            case "012_JA_04":
                return new CardInfo_012_JA_04();
            case "013_JA_04":
                return new CardInfo_013_JA_04();
            case "014_JA_04":
                return new CardInfo_014_JA_04();
            case "015_JA_04":
                return new CardInfo_015_JA_04();
            case "016_JA_04":
                return new CardInfo_016_JA_04();
            case "017_JA_04":
                return new CardInfo_017_JA_04();
            case "018_JA_04":
                return new CardInfo_018_JA_04();
            case "019_JA_04":
                return new CardInfo_019_JA_04();
            case "020_JA_04":
                return new CardInfo_020_JA_04();
            case "021_JA_04":
                return new CardInfo_021_JA_04();
            case "022_JA_04":
                return new CardInfo_022_JA_04();
            case "023_JA_04":
                return new CardInfo_023_JA_04();
            case "024_JA_04":
                return new CardInfo_024_JA_04();
            case "025_JA_04":
                return new CardInfo_025_JA_04();
            case "026_JA_04":
                return new CardInfo_026_JA_04();
            case "027_JA_04":
                return new CardInfo_027_JA_04();
            case "028_JA_04":
                return new CardInfo_028_JA_04();
            case "029_JA_04":
                return new CardInfo_029_JA_04();
            case "030_JA_04":
                return new CardInfo_030_JA_04();
            case "031_JA_04":
                return new CardInfo_031_JA_04();
            case "032_JA_04":
                return new CardInfo_032_JA_04();
            case "033_JA_04":
                return new CardInfo_033_JA_04();
            case "034_JA_04":
                return new CardInfo_034_JA_04();
            case "035_JA_04":
                return new CardInfo_035_JA_04();
            case "036_JA_04":
                return new CardInfo_036_JA_04();
            case "037_JA_04":
                return new CardInfo_037_JA_04();
            case "038_JA_04":
                return new CardInfo_038_JA_04();
            case "039_JA_04":
                return new CardInfo_039_JA_04();
            case "040_JA_04":
                return new CardInfo_040_JA_04();
            case "041_JA_04":
                return new CardInfo_041_JA_04();
            case "042_JA_04":
                return new CardInfo_042_JA_04();
            case "043_JA_04":
                return new CardInfo_043_JA_04();
            case "044_JA_04":
                return new CardInfo_044_JA_04();
            case "045_JA_04":
                return new CardInfo_045_JA_04();
            case "046_JA_04":
                return new CardInfo_046_JA_04();
            case "047_JA_04":
                return new CardInfo_047_JA_04();
            case "048_JA_04":
                return new CardInfo_048_JA_04();
            case "049_JA_04":
                return new CardInfo_049_JA_04();
            case "050_JA_04":
                return new CardInfo_050_JA_04();
            case "051_JA_04":
                return new CardInfo_051_JA_04();
            case "052_JA_04":
                return new CardInfo_052_JA_04();
            case "053_JA_04":
                return new CardInfo_053_JA_04();
            case "054_JA_04":
                return new CardInfo_054_JA_04();
            case "055_JA_04":
                return new CardInfo_055_JA_04();
            case "056_JA_04":
                return new CardInfo_056_JA_04();
            case "057_JA_04":
                return new CardInfo_057_JA_04();
            case "058_JA_04":
                return new CardInfo_058_JA_04();
            case "059_JA_04":
                return new CardInfo_059_JA_04();
            case "060_JA_04":
                return new CardInfo_060_JA_04();
            case "061_JA_04":
                return new CardInfo_061_JA_04();
            case "062_JA_04":
                return new CardInfo_062_JA_04();
            case "063_JA_04":
                return new CardInfo_063_JA_04();
            case "064_JA_04":
                return new CardInfo_064_JA_04();
            case "065_JA_04":
                return new CardInfo_065_JA_04();
            case "066_JA_04":
                return new CardInfo_066_JA_04();
            case "067_JA_04":
                return new CardInfo_067_JA_04();
            case "068_JA_04":
                return new CardInfo_068_JA_04();
            case "069_JA_04":
                return new CardInfo_069_JA_04();
            case "070_JA_04":
                return new CardInfo_070_JA_04();
            case "071_JA_04":
                return new CardInfo_071_JA_04();
            case "072_JA_04":
                return new CardInfo_072_JA_04();
            case "073_JA_04":
                return new CardInfo_073_JA_04();
            case "074_JA_04":
                return new CardInfo_074_JA_04();
            case "075_JA_04":
                return new CardInfo_075_JA_04();
            case "076_JA_04":
                return new CardInfo_076_JA_04();
            case "077_JA_04":
                return new CardInfo_077_JA_04();
            case "078_JA_04":
                return new CardInfo_078_JA_04();
            case "079_JA_04":
                return new CardInfo_079_JA_04();
            case "080_JA_04":
                return new CardInfo_080_JA_04();
            case "081_JA_04":
                return new CardInfo_081_JA_04();
            case "082_JA_04":
                return new CardInfo_082_JA_04();
            case "083_JA_04":
                return new CardInfo_083_JA_04();
            case "084_JA_04":
                return new CardInfo_084_JA_04();
            case "085_JA_04":
                return new CardInfo_085_JA_04();
            case "086_JA_04":
                return new CardInfo_086_JA_04();
            case "087_JA_04":
                return new CardInfo_087_JA_04();
            case "088_JA_04":
                return new CardInfo_088_JA_04();
            case "089_JA_04":
                return new CardInfo_089_JA_04();
            case "090_JA_04":
                return new CardInfo_090_JA_04();
            case "091_JA_04":
                return new CardInfo_091_JA_04();
            case "092_JA_04":
                return new CardInfo_092_JA_04();
            case "093_JA_04":
                return new CardInfo_093_JA_04();
            case "094_JA_04":
                return new CardInfo_094_JA_04();
            case "095_JA_04":
                return new CardInfo_095_JA_04();
            case "096_JA_04":
                return new CardInfo_096_JA_04();
            case "097_JA_04":
                return new CardInfo_097_JA_04();
            case "098_JA_04":
                return new CardInfo_098_JA_04();
            case "099_JA_04":
                return new CardInfo_099_JA_04();
            case "100_JA_04":
                return new CardInfo_100_JA_04();
            case "101_JA_04":
                return new CardInfo_101_JA_04();
            case "102_JA_04":
                return new CardInfo_102_JA_04();
            case "103_JA_04":
                return new CardInfo_103_JA_04();
            case "104_JA_04":
                return new CardInfo_104_JA_04();
            case "105_JA_04":
                return new CardInfo_105_JA_04();
            case "106_JA_04":
                return new CardInfo_106_JA_04();
            case "107_JA_04":
                return new CardInfo_107_JA_04();
            case "108_JA_04":
                return new CardInfo_108_JA_04();
            case "109_JA_04":
                return new CardInfo_109_JA_04();
            case "110_JA_04":
                return new CardInfo_110_JA_04();
            case "111_JA_04":
                return new CardInfo_111_JA_04();
            case "112_JA_04":
                return new CardInfo_112_JA_04();
            case "113_JA_04":
                return new CardInfo_113_JA_04();
            case "114_JA_04":
                return new CardInfo_114_JA_04();
            case "115_JA_04":
                return new CardInfo_115_JA_04();
            case "116_JA_04":
                return new CardInfo_116_JA_04();
            case "117_JA_04":
                return new CardInfo_117_JA_04();
            case "118_JA_04":
                return new CardInfo_118_JA_04();
            case "119_JA_04":
                return new CardInfo_119_JA_04();
            case "120_JA_04":
                return new CardInfo_120_JA_04();
            case "121_JA_04":
                return new CardInfo_121_JA_04();
            case "122_JA_04":
                return new CardInfo_122_JA_04();
            case "123_JA_04":
                return new CardInfo_123_JA_04();
            case "124_JA_04":
                return new CardInfo_124_JA_04();
            case "125_JA_04":
                return new CardInfo_125_JA_04();
            case "126_JA_04":
                return new CardInfo_126_JA_04();
            case "127_JA_04":
                return new CardInfo_127_JA_04();
            case "128_JA_04":
                return new CardInfo_128_JA_04();
            case "129_JA_04":
                return new CardInfo_129_JA_04();
            case "130_JA_04":
                return new CardInfo_130_JA_04();
            case "131_JA_04":
                return new CardInfo_131_JA_04();
            case "132_JA_04":
                return new CardInfo_132_JA_04();
            case "133_JA_04":
                return new CardInfo_133_JA_04();
            case "134_JA_04":
                return new CardInfo_134_JA_04();
            case "135_JA_04":
                return new CardInfo_135_JA_04();
            case "136_JA_04":
                return new CardInfo_136_JA_04();
            case "137_JA_04":
                return new CardInfo_137_JA_04();
            case "138_JA_04":
                return new CardInfo_138_JA_04();
            case "139_JA_04":
                return new CardInfo_139_JA_04();
            case "140_JA_04":
                return new CardInfo_140_JA_04();
            case "141_JA_04":
                return new CardInfo_141_JA_04();
            case "142_JA_04":
                return new CardInfo_142_JA_04();
            case "143_JA_04":
                return new CardInfo_143_JA_04();
            case "144_JA_04":
                return new CardInfo_144_JA_04();
            case "145_JA_04":
                return new CardInfo_145_JA_04();
            case "146_JA_04":
                return new CardInfo_146_JA_04();
            case "147_JA_04":
                return new CardInfo_147_JA_04();
            case "148_JA_04":
                return new CardInfo_148_JA_04();
            case "149_JA_04":
                return new CardInfo_149_JA_04();
            case "150_JA_04":
                return new CardInfo_150_JA_04();
            case "151_JA_04":
                return new CardInfo_151_JA_04();
            case "152_JA_04":
                return new CardInfo_152_JA_04();
            case "153_JA_04":
                return new CardInfo_153_JA_04();
            case "154_JA_04":
                return new CardInfo_154_JA_04();
            case "155_JA_04":
                return new CardInfo_155_JA_04();
            case "156_JA_04":
                return new CardInfo_156_JA_04();
            case "157_JA_04":
                return new CardInfo_157_JA_04();
            case "158_JA_04":
                return new CardInfo_158_JA_04();
            case "159_JA_04":
                return new CardInfo_159_JA_04();
            case "160_JA_04":
                return new CardInfo_160_JA_04();
            case "161_JA_04":
                return new CardInfo_161_JA_04();
            case "162_JA_04":
                return new CardInfo_162_JA_04();
            case "163_JA_04":
                return new CardInfo_163_JA_04();
            case "164_JA_04":
                return new CardInfo_164_JA_04();
            case "165_JA_04":
                return new CardInfo_165_JA_04();
            case "166_JA_04":
                return new CardInfo_166_JA_04();
            case "167_JA_04":
                return new CardInfo_167_JA_04();
            case "168_JA_04":
                return new CardInfo_168_JA_04();
            case "169_JA_04":
                return new CardInfo_169_JA_04();
            case "170_JA_04":
                return new CardInfo_170_JA_04();
            case "171_JA_04":
                return new CardInfo_171_JA_04();
            case "172_JA_04":
                return new CardInfo_172_JA_04();
            case "173_JA_04":
                return new CardInfo_173_JA_04();
            case "174_JA_04":
                return new CardInfo_174_JA_04();
            case "175_JA_04":
                return new CardInfo_175_JA_04();
            case "176_JA_04":
                return new CardInfo_176_JA_04();
            case "177_JA_04":
                return new CardInfo_177_JA_04();
            case "178_JA_04":
                return new CardInfo_178_JA_04();
            case "179_JA_04":
                return new CardInfo_179_JA_04();
            case "180_JA_04":
                return new CardInfo_180_JA_04();
            case "181_JA_04":
                return new CardInfo_181_JA_04();
            case "182_JA_04":
                return new CardInfo_182_JA_04();
            case "183_JA_04":
                return new CardInfo_183_JA_04();
            case "184_JA_04":
                return new CardInfo_184_JA_04();
            case "185_JA_04":
                return new CardInfo_185_JA_04();
            case "186_JA_04":
                return new CardInfo_186_JA_04();
            case "187_JA_04":
                return new CardInfo_187_JA_04();
            case "188_JA_04":
                return new CardInfo_188_JA_04();
            case "189_JA_04":
                return new CardInfo_189_JA_04();
            case "190_JA_04":
                return new CardInfo_190_JA_04();
            case "191_JA_04":
                return new CardInfo_191_JA_04();
            case "192_JA_04":
                return new CardInfo_192_JA_04();
            case "193_JA_04":
                return new CardInfo_193_JA_04();
            case "194_JA_04":
                return new CardInfo_194_JA_04();
            case "195_JA_04":
                return new CardInfo_195_JA_04();
            case "196_JA_04":
                return new CardInfo_196_JA_04();
            case "197_JA_04":
                return new CardInfo_197_JA_04();
            case "198_JA_04":
                return new CardInfo_198_JA_04();
            case "199_JA_04":
                return new CardInfo_199_JA_04();
            case "200_JA_04":
                return new CardInfo_200_JA_04();
            case "201_JA_04":
                return new CardInfo_201_JA_04();
            case "202_JA_04":
                return new CardInfo_202_JA_04();
            case "203_JA_04":
                return new CardInfo_203_JA_04();
            case "204_JA_04":
                return new CardInfo_204_JA_04();
            case "205_JA_04":
                return new CardInfo_205_JA_04();
            case "206_JA_04":
                return new CardInfo_206_JA_04();
            case "207_JA_04":
                return new CardInfo_207_JA_04();
            case "208_JA_04":
                return new CardInfo_208_JA_04();
            case "209_JA_04":
                return new CardInfo_209_JA_04();
            case "210_JA_04":
                return new CardInfo_210_JA_04();
            case "211_JA_04":
                return new CardInfo_211_JA_04();
            case "212_JA_04":
                return new CardInfo_212_JA_04();
            case "213_JA_04":
                return new CardInfo_213_JA_04();
            case "214_JA_04":
                return new CardInfo_214_JA_04();
            case "215_JA_04":
                return new CardInfo_215_JA_04();
            case "216_JA_04":
                return new CardInfo_216_JA_04();
            case "217_JA_04":
                return new CardInfo_217_JA_04();
            case "218_JA_04":
                return new CardInfo_218_JA_04();
            case "219_JA_04":
                return new CardInfo_219_JA_04();
            case "220_JA_04":
                return new CardInfo_220_JA_04();
            case "221_JA_04":
                return new CardInfo_221_JA_04();
            case "222_JA_04":
                return new CardInfo_222_JA_04();
        }

        switch (paramater)
        {
            case "001_JA_05":
                return new CardInfo_001_JA_05();
            case "002_JA_05":
                return new CardInfo_002_JA_05();
            case "003_JA_05":
                return new CardInfo_003_JA_05();
            case "004_JA_05":
                return new CardInfo_004_JA_05();
            case "005_JA_05":
                return new CardInfo_005_JA_05();
            case "006_JA_05":
                return new CardInfo_006_JA_05();
            case "007_JA_05":
                return new CardInfo_007_JA_05();
            case "008_JA_05":
                return new CardInfo_008_JA_05();
            case "009_JA_05":
                return new CardInfo_009_JA_05();
            case "010_JA_05":
                return new CardInfo_010_JA_05();
            case "011_JA_05":
                return new CardInfo_011_JA_05();
            case "012_JA_05":
                return new CardInfo_012_JA_05();
            case "013_JA_05":
                return new CardInfo_013_JA_05();
            case "014_JA_05":
                return new CardInfo_014_JA_05();
            case "015_JA_05":
                return new CardInfo_015_JA_05();
            case "016_JA_05":
                return new CardInfo_016_JA_05();
            case "017_JA_05":
                return new CardInfo_017_JA_05();
            case "018_JA_05":
                return new CardInfo_018_JA_05();
            case "019_JA_05":
                return new CardInfo_019_JA_05();
            case "020_JA_05":
                return new CardInfo_020_JA_05();
            case "021_JA_05":
                return new CardInfo_021_JA_05();
            case "022_JA_05":
                return new CardInfo_022_JA_05();
            case "023_JA_05":
                return new CardInfo_023_JA_05();
            case "024_JA_05":
                return new CardInfo_024_JA_05();
            case "025_JA_05":
                return new CardInfo_025_JA_05();
            case "026_JA_05":
                return new CardInfo_026_JA_05();
            case "027_JA_05":
                return new CardInfo_027_JA_05();
            case "028_JA_05":
                return new CardInfo_028_JA_05();
            case "029_JA_05":
                return new CardInfo_029_JA_05();
            case "030_JA_05":
                return new CardInfo_030_JA_05();
            case "031_JA_05":
                return new CardInfo_031_JA_05();
            case "032_JA_05":
                return new CardInfo_032_JA_05();
            case "033_JA_05":
                return new CardInfo_033_JA_05();
            case "034_JA_05":
                return new CardInfo_034_JA_05();
            case "035_JA_05":
                return new CardInfo_035_JA_05();
            case "036_JA_05":
                return new CardInfo_036_JA_05();
            case "037_JA_05":
                return new CardInfo_037_JA_05();
            case "038_JA_05":
                return new CardInfo_038_JA_05();
            case "039_JA_05":
                return new CardInfo_039_JA_05();
            case "040_JA_05":
                return new CardInfo_040_JA_05();
            case "041_JA_05":
                return new CardInfo_041_JA_05();
            case "042_JA_05":
                return new CardInfo_042_JA_05();
            case "043_JA_05":
                return new CardInfo_043_JA_05();
            case "044_JA_05":
                return new CardInfo_044_JA_05();
            case "045_JA_05":
                return new CardInfo_045_JA_05();
            case "046_JA_05":
                return new CardInfo_046_JA_05();
            case "047_JA_05":
                return new CardInfo_047_JA_05();
            case "048_JA_05":
                return new CardInfo_048_JA_05();
            case "049_JA_05":
                return new CardInfo_049_JA_05();
            case "050_JA_05":
                return new CardInfo_050_JA_05();
            case "051_JA_05":
                return new CardInfo_051_JA_05();
            case "052_JA_05":
                return new CardInfo_052_JA_05();
            case "053_JA_05":
                return new CardInfo_053_JA_05();
            case "054_JA_05":
                return new CardInfo_054_JA_05();
            case "055_JA_05":
                return new CardInfo_055_JA_05();
            case "056_JA_05":
                return new CardInfo_056_JA_05();
            case "057_JA_05":
                return new CardInfo_057_JA_05();
            case "058_JA_05":
                return new CardInfo_058_JA_05();
            case "059_JA_05":
                return new CardInfo_059_JA_05();
            case "060_JA_05":
                return new CardInfo_060_JA_05();
            case "061_JA_05":
                return new CardInfo_061_JA_05();
            case "062_JA_05":
                return new CardInfo_062_JA_05();
            case "063_JA_05":
                return new CardInfo_063_JA_05();
            case "064_JA_05":
                return new CardInfo_064_JA_05();
            case "065_JA_05":
                return new CardInfo_065_JA_05();
            case "066_JA_05":
                return new CardInfo_066_JA_05();
            case "067_JA_05":
                return new CardInfo_067_JA_05();
            case "068_JA_05":
                return new CardInfo_068_JA_05();
            case "069_JA_05":
                return new CardInfo_069_JA_05();
            case "070_JA_05":
                return new CardInfo_070_JA_05();
            case "071_JA_05":
                return new CardInfo_071_JA_05();
            case "072_JA_05":
                return new CardInfo_072_JA_05();
            case "073_JA_05":
                return new CardInfo_073_JA_05();
            case "074_JA_05":
                return new CardInfo_074_JA_05();
            case "075_JA_05":
                return new CardInfo_075_JA_05();
            case "076_JA_05":
                return new CardInfo_076_JA_05();
            case "077_JA_05":
                return new CardInfo_077_JA_05();
            case "078_JA_05":
                return new CardInfo_078_JA_05();
            case "079_JA_05":
                return new CardInfo_079_JA_05();
            case "080_JA_05":
                return new CardInfo_080_JA_05();
            case "081_JA_05":
                return new CardInfo_081_JA_05();
            case "082_JA_05":
                return new CardInfo_082_JA_05();
            case "083_JA_05":
                return new CardInfo_083_JA_05();
            case "084_JA_05":
                return new CardInfo_084_JA_05();
            case "085_JA_05":
                return new CardInfo_085_JA_05();
            case "086_JA_05":
                return new CardInfo_086_JA_05();
            case "087_JA_05":
                return new CardInfo_087_JA_05();
            case "088_JA_05":
                return new CardInfo_088_JA_05();
            case "089_JA_05":
                return new CardInfo_089_JA_05();
            case "090_JA_05":
                return new CardInfo_090_JA_05();
            case "091_JA_05":
                return new CardInfo_091_JA_05();
            case "092_JA_05":
                return new CardInfo_092_JA_05();
            case "093_JA_05":
                return new CardInfo_093_JA_05();
            case "094_JA_05":
                return new CardInfo_094_JA_05();
            case "095_JA_05":
                return new CardInfo_095_JA_05();
            case "096_JA_05":
                return new CardInfo_096_JA_05();
            case "097_JA_05":
                return new CardInfo_097_JA_05();
            case "098_JA_05":
                return new CardInfo_098_JA_05();
            case "099_JA_05":
                return new CardInfo_099_JA_05();
            case "100_JA_05":
                return new CardInfo_100_JA_05();
            case "101_JA_05":
                return new CardInfo_101_JA_05();
            case "102_JA_05":
                return new CardInfo_102_JA_05();
            case "103_JA_05":
                return new CardInfo_103_JA_05();
            case "104_JA_05":
                return new CardInfo_104_JA_05();
            case "105_JA_05":
                return new CardInfo_105_JA_05();
            case "106_JA_05":
                return new CardInfo_106_JA_05();
            case "107_JA_05":
                return new CardInfo_107_JA_05();
            case "108_JA_05":
                return new CardInfo_108_JA_05();
            case "109_JA_05":
                return new CardInfo_109_JA_05();
            case "110_JA_05":
                return new CardInfo_110_JA_05();
            case "111_JA_05":
                return new CardInfo_111_JA_05();
            case "112_JA_05":
                return new CardInfo_112_JA_05();
            case "113_JA_05":
                return new CardInfo_113_JA_05();
            case "114_JA_05":
                return new CardInfo_114_JA_05();
            case "115_JA_05":
                return new CardInfo_115_JA_05();
            case "116_JA_05":
                return new CardInfo_116_JA_05();
            case "117_JA_05":
                return new CardInfo_117_JA_05();
            case "118_JA_05":
                return new CardInfo_118_JA_05();
            case "119_JA_05":
                return new CardInfo_119_JA_05();
            case "120_JA_05":
                return new CardInfo_120_JA_05();
            case "121_JA_05":
                return new CardInfo_121_JA_05();
            case "122_JA_05":
                return new CardInfo_122_JA_05();
            case "123_JA_05":
                return new CardInfo_123_JA_05();
            case "124_JA_05":
                return new CardInfo_124_JA_05();
            case "125_JA_05":
                return new CardInfo_125_JA_05();
            case "126_JA_05":
                return new CardInfo_126_JA_05();
            case "127_JA_05":
                return new CardInfo_127_JA_05();
            case "128_JA_05":
                return new CardInfo_128_JA_05();
            case "129_JA_05":
                return new CardInfo_129_JA_05();
            case "130_JA_05":
                return new CardInfo_130_JA_05();
            case "131_JA_05":
                return new CardInfo_131_JA_05();
            case "132_JA_05":
                return new CardInfo_132_JA_05();
            case "133_JA_05":
                return new CardInfo_133_JA_05();
            case "134_JA_05":
                return new CardInfo_134_JA_05();
            case "135_JA_05":
                return new CardInfo_135_JA_05();
            case "136_JA_05":
                return new CardInfo_136_JA_05();
            case "137_JA_05":
                return new CardInfo_137_JA_05();
            case "138_JA_05":
                return new CardInfo_138_JA_05();
            case "139_JA_05":
                return new CardInfo_139_JA_05();
            case "140_JA_05":
                return new CardInfo_140_JA_05();
            case "141_JA_05":
                return new CardInfo_141_JA_05();
            case "142_JA_05":
                return new CardInfo_142_JA_05();
            case "143_JA_05":
                return new CardInfo_143_JA_05();
            case "144_JA_05":
                return new CardInfo_144_JA_05();
            case "145_JA_05":
                return new CardInfo_145_JA_05();
            case "146_JA_05":
                return new CardInfo_146_JA_05();
            case "147_JA_05":
                return new CardInfo_147_JA_05();
            case "148_JA_05":
                return new CardInfo_148_JA_05();
            case "149_JA_05":
                return new CardInfo_149_JA_05();
            case "150_JA_05":
                return new CardInfo_150_JA_05();
            case "151_JA_05":
                return new CardInfo_151_JA_05();
            case "152_JA_05":
                return new CardInfo_152_JA_05();
            case "153_JA_05":
                return new CardInfo_153_JA_05();
            case "154_JA_05":
                return new CardInfo_154_JA_05();
            case "155_JA_05":
                return new CardInfo_155_JA_05();
            case "156_JA_05":
                return new CardInfo_156_JA_05();
            case "157_JA_05":
                return new CardInfo_157_JA_05();
            case "158_JA_05":
                return new CardInfo_158_JA_05();
            case "159_JA_05":
                return new CardInfo_159_JA_05();
            case "160_JA_05":
                return new CardInfo_160_JA_05();
            case "161_JA_05":
                return new CardInfo_161_JA_05();
            case "162_JA_05":
                return new CardInfo_162_JA_05();
            case "163_JA_05":
                return new CardInfo_163_JA_05();
            case "164_JA_05":
                return new CardInfo_164_JA_05();
            case "165_JA_05":
                return new CardInfo_165_JA_05();
            case "166_JA_05":
                return new CardInfo_166_JA_05();
            case "167_JA_05":
                return new CardInfo_167_JA_05();
            case "168_JA_05":
                return new CardInfo_168_JA_05();
            case "169_JA_05":
                return new CardInfo_169_JA_05();
            case "170_JA_05":
                return new CardInfo_170_JA_05();
            case "171_JA_05":
                return new CardInfo_171_JA_05();
            case "172_JA_05":
                return new CardInfo_172_JA_05();
            case "173_JA_05":
                return new CardInfo_173_JA_05();
            case "174_JA_05":
                return new CardInfo_174_JA_05();
            case "175_JA_05":
                return new CardInfo_175_JA_05();
            case "176_JA_05":
                return new CardInfo_176_JA_05();
            case "177_JA_05":
                return new CardInfo_177_JA_05();
            case "178_JA_05":
                return new CardInfo_178_JA_05();
            case "179_JA_05":
                return new CardInfo_179_JA_05();
            case "180_JA_05":
                return new CardInfo_180_JA_05();
            case "181_JA_05":
                return new CardInfo_181_JA_05();
            case "182_JA_05":
                return new CardInfo_182_JA_05();
            case "183_JA_05":
                return new CardInfo_183_JA_05();
            case "184_JA_05":
                return new CardInfo_184_JA_05();
            case "185_JA_05":
                return new CardInfo_185_JA_05();
            case "186_JA_05":
                return new CardInfo_186_JA_05();
            case "187_JA_05":
                return new CardInfo_187_JA_05();
            case "188_JA_05":
                return new CardInfo_188_JA_05();
            case "189_JA_05":
                return new CardInfo_189_JA_05();
            case "190_JA_05":
                return new CardInfo_190_JA_05();
            case "191_JA_05":
                return new CardInfo_191_JA_05();
            case "192_JA_05":
                return new CardInfo_192_JA_05();
            case "193_JA_05":
                return new CardInfo_193_JA_05();
            case "194_JA_05":
                return new CardInfo_194_JA_05();
            case "195_JA_05":
                return new CardInfo_195_JA_05();
            case "196_JA_05":
                return new CardInfo_196_JA_05();
            case "197_JA_05":
                return new CardInfo_197_JA_05();
            case "198_JA_05":
                return new CardInfo_198_JA_05();
            case "199_JA_05":
                return new CardInfo_199_JA_05();
            case "200_JA_05":
                return new CardInfo_200_JA_05();
            case "201_JA_05":
                return new CardInfo_201_JA_05();
            case "202_JA_05":
                return new CardInfo_202_JA_05();
            case "203_JA_05":
                return new CardInfo_203_JA_05();
            case "204_JA_05":
                return new CardInfo_204_JA_05();
            case "205_JA_05":
                return new CardInfo_205_JA_05();
            case "206_JA_05":
                return new CardInfo_206_JA_05();
            case "207_JA_05":
                return new CardInfo_207_JA_05();
            case "208_JA_05":
                return new CardInfo_208_JA_05();
            case "209_JA_05":
                return new CardInfo_209_JA_05();
            case "210_JA_05":
                return new CardInfo_210_JA_05();
            case "211_JA_05":
                return new CardInfo_211_JA_05();
            case "212_JA_05":
                return new CardInfo_212_JA_05();
            case "213_JA_05":
                return new CardInfo_213_JA_05();
            case "214_JA_05":
                return new CardInfo_214_JA_05();
            case "215_JA_05":
                return new CardInfo_215_JA_05();
            case "216_JA_05":
                return new CardInfo_216_JA_05();
            case "217_JA_05":
                return new CardInfo_217_JA_05();
            case "218_JA_05":
                return new CardInfo_218_JA_05();
            case "219_JA_05":
                return new CardInfo_219_JA_05();
            case "220_JA_05":
                return new CardInfo_220_JA_05();
            case "221_JA_05":
                return new CardInfo_221_JA_05();
            case "222_JA_05":
                return new CardInfo_222_JA_05();
        }

        switch (paramater)
        {
            case "001_JA_06":
                return new CardInfo_001_JA_06();
            case "002_JA_06":
                return new CardInfo_002_JA_06();
            case "003_JA_06":
                return new CardInfo_003_JA_06();
            case "004_JA_06":
                return new CardInfo_004_JA_06();
            case "005_JA_06":
                return new CardInfo_005_JA_06();
            case "006_JA_06":
                return new CardInfo_006_JA_06();
            case "007_JA_06":
                return new CardInfo_007_JA_06();
            case "008_JA_06":
                return new CardInfo_008_JA_06();
            case "009_JA_06":
                return new CardInfo_009_JA_06();
            case "010_JA_06":
                return new CardInfo_010_JA_06();
            case "011_JA_06":
                return new CardInfo_011_JA_06();
            case "012_JA_06":
                return new CardInfo_012_JA_06();
            case "013_JA_06":
                return new CardInfo_013_JA_06();
            case "014_JA_06":
                return new CardInfo_014_JA_06();
            case "015_JA_06":
                return new CardInfo_015_JA_06();
            case "016_JA_06":
                return new CardInfo_016_JA_06();
            case "017_JA_06":
                return new CardInfo_017_JA_06();
            case "018_JA_06":
                return new CardInfo_018_JA_06();
            case "019_JA_06":
                return new CardInfo_019_JA_06();
            case "020_JA_06":
                return new CardInfo_020_JA_06();
            case "021_JA_06":
                return new CardInfo_021_JA_06();
            case "022_JA_06":
                return new CardInfo_022_JA_06();
            case "023_JA_06":
                return new CardInfo_023_JA_06();
            case "024_JA_06":
                return new CardInfo_024_JA_06();
            case "025_JA_06":
                return new CardInfo_025_JA_06();
            case "026_JA_06":
                return new CardInfo_026_JA_06();
            case "027_JA_06":
                return new CardInfo_027_JA_06();
            case "028_JA_06":
                return new CardInfo_028_JA_06();
            case "029_JA_06":
                return new CardInfo_029_JA_06();
            case "030_JA_06":
                return new CardInfo_030_JA_06();
            case "031_JA_06":
                return new CardInfo_031_JA_06();
            case "032_JA_06":
                return new CardInfo_032_JA_06();
            case "033_JA_06":
                return new CardInfo_033_JA_06();
            case "034_JA_06":
                return new CardInfo_034_JA_06();
            case "035_JA_06":
                return new CardInfo_035_JA_06();
            case "036_JA_06":
                return new CardInfo_036_JA_06();
            case "037_JA_06":
                return new CardInfo_037_JA_06();
            case "038_JA_06":
                return new CardInfo_038_JA_06();
            case "039_JA_06":
                return new CardInfo_039_JA_06();
            case "040_JA_06":
                return new CardInfo_040_JA_06();
            case "041_JA_06":
                return new CardInfo_041_JA_06();
            case "042_JA_06":
                return new CardInfo_042_JA_06();
            case "043_JA_06":
                return new CardInfo_043_JA_06();
            case "044_JA_06":
                return new CardInfo_044_JA_06();
            case "045_JA_06":
                return new CardInfo_045_JA_06();
            case "046_JA_06":
                return new CardInfo_046_JA_06();
            case "047_JA_06":
                return new CardInfo_047_JA_06();
            case "048_JA_06":
                return new CardInfo_048_JA_06();
            case "049_JA_06":
                return new CardInfo_049_JA_06();
            case "050_JA_06":
                return new CardInfo_050_JA_06();
            case "051_JA_06":
                return new CardInfo_051_JA_06();
            case "052_JA_06":
                return new CardInfo_052_JA_06();
            case "053_JA_06":
                return new CardInfo_053_JA_06();
            case "054_JA_06":
                return new CardInfo_054_JA_06();
            case "055_JA_06":
                return new CardInfo_055_JA_06();
            case "056_JA_06":
                return new CardInfo_056_JA_06();
            case "057_JA_06":
                return new CardInfo_057_JA_06();
            case "058_JA_06":
                return new CardInfo_058_JA_06();
            case "059_JA_06":
                return new CardInfo_059_JA_06();
            case "060_JA_06":
                return new CardInfo_060_JA_06();
            case "061_JA_06":
                return new CardInfo_061_JA_06();
            case "062_JA_06":
                return new CardInfo_062_JA_06();
            case "063_JA_06":
                return new CardInfo_063_JA_06();
            case "064_JA_06":
                return new CardInfo_064_JA_06();
            case "065_JA_06":
                return new CardInfo_065_JA_06();
            case "066_JA_06":
                return new CardInfo_066_JA_06();
            case "067_JA_06":
                return new CardInfo_067_JA_06();
            case "068_JA_06":
                return new CardInfo_068_JA_06();
            case "069_JA_06":
                return new CardInfo_069_JA_06();
            case "070_JA_06":
                return new CardInfo_070_JA_06();
            case "071_JA_06":
                return new CardInfo_071_JA_06();
            case "072_JA_06":
                return new CardInfo_072_JA_06();
            case "073_JA_06":
                return new CardInfo_073_JA_06();
            case "074_JA_06":
                return new CardInfo_074_JA_06();
            case "075_JA_06":
                return new CardInfo_075_JA_06();
            case "076_JA_06":
                return new CardInfo_076_JA_06();
            case "077_JA_06":
                return new CardInfo_077_JA_06();
            case "078_JA_06":
                return new CardInfo_078_JA_06();
            case "079_JA_06":
                return new CardInfo_079_JA_06();
            case "080_JA_06":
                return new CardInfo_080_JA_06();
            case "081_JA_06":
                return new CardInfo_081_JA_06();
            case "082_JA_06":
                return new CardInfo_082_JA_06();
            case "083_JA_06":
                return new CardInfo_083_JA_06();
            case "084_JA_06":
                return new CardInfo_084_JA_06();
            case "085_JA_06":
                return new CardInfo_085_JA_06();
            case "086_JA_06":
                return new CardInfo_086_JA_06();
            case "087_JA_06":
                return new CardInfo_087_JA_06();
            case "088_JA_06":
                return new CardInfo_088_JA_06();
            case "089_JA_06":
                return new CardInfo_089_JA_06();
            case "090_JA_06":
                return new CardInfo_090_JA_06();
            case "091_JA_06":
                return new CardInfo_091_JA_06();
            case "092_JA_06":
                return new CardInfo_092_JA_06();
            case "093_JA_06":
                return new CardInfo_093_JA_06();
            case "094_JA_06":
                return new CardInfo_094_JA_06();
            case "095_JA_06":
                return new CardInfo_095_JA_06();
            case "096_JA_06":
                return new CardInfo_096_JA_06();
            case "097_JA_06":
                return new CardInfo_097_JA_06();
            case "098_JA_06":
                return new CardInfo_098_JA_06();
            case "099_JA_06":
                return new CardInfo_099_JA_06();
            case "100_JA_06":
                return new CardInfo_100_JA_06();
            case "101_JA_06":
                return new CardInfo_101_JA_06();
            case "102_JA_06":
                return new CardInfo_102_JA_06();
            case "103_JA_06":
                return new CardInfo_103_JA_06();
            case "104_JA_06":
                return new CardInfo_104_JA_06();
            case "105_JA_06":
                return new CardInfo_105_JA_06();
            case "106_JA_06":
                return new CardInfo_106_JA_06();
            case "107_JA_06":
                return new CardInfo_107_JA_06();
            case "108_JA_06":
                return new CardInfo_108_JA_06();
            case "109_JA_06":
                return new CardInfo_109_JA_06();
            case "110_JA_06":
                return new CardInfo_110_JA_06();
            case "111_JA_06":
                return new CardInfo_111_JA_06();
            case "112_JA_06":
                return new CardInfo_112_JA_06();
            case "113_JA_06":
                return new CardInfo_113_JA_06();
            case "114_JA_06":
                return new CardInfo_114_JA_06();
            case "115_JA_06":
                return new CardInfo_115_JA_06();
            case "116_JA_06":
                return new CardInfo_116_JA_06();
            case "117_JA_06":
                return new CardInfo_117_JA_06();
            case "118_JA_06":
                return new CardInfo_118_JA_06();
            case "119_JA_06":
                return new CardInfo_119_JA_06();
            case "120_JA_06":
                return new CardInfo_120_JA_06();
            case "121_JA_06":
                return new CardInfo_121_JA_06();
            case "122_JA_06":
                return new CardInfo_122_JA_06();
            case "123_JA_06":
                return new CardInfo_123_JA_06();
            case "124_JA_06":
                return new CardInfo_124_JA_06();
            case "125_JA_06":
                return new CardInfo_125_JA_06();
            case "126_JA_06":
                return new CardInfo_126_JA_06();
            case "127_JA_06":
                return new CardInfo_127_JA_06();
            case "128_JA_06":
                return new CardInfo_128_JA_06();
            case "129_JA_06":
                return new CardInfo_129_JA_06();
            case "130_JA_06":
                return new CardInfo_130_JA_06();
            case "131_JA_06":
                return new CardInfo_131_JA_06();
            case "132_JA_06":
                return new CardInfo_132_JA_06();
            case "133_JA_06":
                return new CardInfo_133_JA_06();
            case "134_JA_06":
                return new CardInfo_134_JA_06();
            case "135_JA_06":
                return new CardInfo_135_JA_06();
            case "136_JA_06":
                return new CardInfo_136_JA_06();
            case "137_JA_06":
                return new CardInfo_137_JA_06();
            case "138_JA_06":
                return new CardInfo_138_JA_06();
            case "139_JA_06":
                return new CardInfo_139_JA_06();
            case "140_JA_06":
                return new CardInfo_140_JA_06();
            case "141_JA_06":
                return new CardInfo_141_JA_06();
            case "142_JA_06":
                return new CardInfo_142_JA_06();
            case "143_JA_06":
                return new CardInfo_143_JA_06();
            case "144_JA_06":
                return new CardInfo_144_JA_06();
            case "145_JA_06":
                return new CardInfo_145_JA_06();
            case "146_JA_06":
                return new CardInfo_146_JA_06();
            case "147_JA_06":
                return new CardInfo_147_JA_06();
            case "148_JA_06":
                return new CardInfo_148_JA_06();
            case "149_JA_06":
                return new CardInfo_149_JA_06();
            case "150_JA_06":
                return new CardInfo_150_JA_06();
            case "151_JA_06":
                return new CardInfo_151_JA_06();
            case "152_JA_06":
                return new CardInfo_152_JA_06();
            case "153_JA_06":
                return new CardInfo_153_JA_06();
            case "154_JA_06":
                return new CardInfo_154_JA_06();
            case "155_JA_06":
                return new CardInfo_155_JA_06();
            case "156_JA_06":
                return new CardInfo_156_JA_06();
            case "157_JA_06":
                return new CardInfo_157_JA_06();
            case "158_JA_06":
                return new CardInfo_158_JA_06();
            case "159_JA_06":
                return new CardInfo_159_JA_06();
            case "160_JA_06":
                return new CardInfo_160_JA_06();
            case "161_JA_06":
                return new CardInfo_161_JA_06();
            case "162_JA_06":
                return new CardInfo_162_JA_06();
            case "163_JA_06":
                return new CardInfo_163_JA_06();
            case "164_JA_06":
                return new CardInfo_164_JA_06();
            case "165_JA_06":
                return new CardInfo_165_JA_06();
            case "166_JA_06":
                return new CardInfo_166_JA_06();
            case "167_JA_06":
                return new CardInfo_167_JA_06();
            case "168_JA_06":
                return new CardInfo_168_JA_06();
            case "169_JA_06":
                return new CardInfo_169_JA_06();
            case "170_JA_06":
                return new CardInfo_170_JA_06();
            case "171_JA_06":
                return new CardInfo_171_JA_06();
            case "172_JA_06":
                return new CardInfo_172_JA_06();
            case "173_JA_06":
                return new CardInfo_173_JA_06();
            case "174_JA_06":
                return new CardInfo_174_JA_06();
            case "175_JA_06":
                return new CardInfo_175_JA_06();
            case "176_JA_06":
                return new CardInfo_176_JA_06();
            case "177_JA_06":
                return new CardInfo_177_JA_06();
            case "178_JA_06":
                return new CardInfo_178_JA_06();
            case "179_JA_06":
                return new CardInfo_179_JA_06();
            case "180_JA_06":
                return new CardInfo_180_JA_06();
            case "181_JA_06":
                return new CardInfo_181_JA_06();
            case "182_JA_06":
                return new CardInfo_182_JA_06();
            case "183_JA_06":
                return new CardInfo_183_JA_06();
            case "184_JA_06":
                return new CardInfo_184_JA_06();
            case "185_JA_06":
                return new CardInfo_185_JA_06();
            case "186_JA_06":
                return new CardInfo_186_JA_06();
            case "187_JA_06":
                return new CardInfo_187_JA_06();
            case "188_JA_06":
                return new CardInfo_188_JA_06();
            case "189_JA_06":
                return new CardInfo_189_JA_06();
            case "190_JA_06":
                return new CardInfo_190_JA_06();
            case "191_JA_06":
                return new CardInfo_191_JA_06();
            case "192_JA_06":
                return new CardInfo_192_JA_06();
            case "193_JA_06":
                return new CardInfo_193_JA_06();
            case "194_JA_06":
                return new CardInfo_194_JA_06();
            case "195_JA_06":
                return new CardInfo_195_JA_06();
            case "196_JA_06":
                return new CardInfo_196_JA_06();
            case "197_JA_06":
                return new CardInfo_197_JA_06();
            case "198_JA_06":
                return new CardInfo_198_JA_06();
            case "199_JA_06":
                return new CardInfo_199_JA_06();
            case "200_JA_06":
                return new CardInfo_200_JA_06();
            case "201_JA_06":
                return new CardInfo_201_JA_06();
            case "202_JA_06":
                return new CardInfo_202_JA_06();
            case "203_JA_06":
                return new CardInfo_203_JA_06();
            case "204_JA_06":
                return new CardInfo_204_JA_06();
            case "205_JA_06":
                return new CardInfo_205_JA_06();
            case "206_JA_06":
                return new CardInfo_206_JA_06();
            case "207_JA_06":
                return new CardInfo_207_JA_06();
            case "208_JA_06":
                return new CardInfo_208_JA_06();
            case "209_JA_06":
                return new CardInfo_209_JA_06();
            case "210_JA_06":
                return new CardInfo_210_JA_06();
            case "211_JA_06":
                return new CardInfo_211_JA_06();
            case "212_JA_06":
                return new CardInfo_212_JA_06();
            case "213_JA_06":
                return new CardInfo_213_JA_06();
            case "214_JA_06":
                return new CardInfo_214_JA_06();
            case "215_JA_06":
                return new CardInfo_215_JA_06();
            case "216_JA_06":
                return new CardInfo_216_JA_06();
            case "217_JA_06":
                return new CardInfo_217_JA_06();
            case "218_JA_06":
                return new CardInfo_218_JA_06();
            case "219_JA_06":
                return new CardInfo_219_JA_06();
            case "220_JA_06":
                return new CardInfo_220_JA_06();
            case "221_JA_06":
                return new CardInfo_221_JA_06();
            case "222_JA_06":
                return new CardInfo_222_JA_06();
        }

        switch (paramater)
        {
            case "001_JA_07":
                return new CardInfo_001_JA_07();
            case "002_JA_07":
                return new CardInfo_002_JA_07();
            case "003_JA_07":
                return new CardInfo_003_JA_07();
            case "004_JA_07":
                return new CardInfo_004_JA_07();
            case "005_JA_07":
                return new CardInfo_005_JA_07();
            case "006_JA_07":
                return new CardInfo_006_JA_07();
            case "007_JA_07":
                return new CardInfo_007_JA_07();
            case "008_JA_07":
                return new CardInfo_008_JA_07();
            case "009_JA_07":
                return new CardInfo_009_JA_07();
            case "010_JA_07":
                return new CardInfo_010_JA_07();
            case "011_JA_07":
                return new CardInfo_011_JA_07();
            case "012_JA_07":
                return new CardInfo_012_JA_07();
            case "013_JA_07":
                return new CardInfo_013_JA_07();
            case "014_JA_07":
                return new CardInfo_014_JA_07();
            case "015_JA_07":
                return new CardInfo_015_JA_07();
            case "016_JA_07":
                return new CardInfo_016_JA_07();
            case "017_JA_07":
                return new CardInfo_017_JA_07();
            case "018_JA_07":
                return new CardInfo_018_JA_07();
            case "019_JA_07":
                return new CardInfo_019_JA_07();
            case "020_JA_07":
                return new CardInfo_020_JA_07();
            case "021_JA_07":
                return new CardInfo_021_JA_07();
            case "022_JA_07":
                return new CardInfo_022_JA_07();
            case "023_JA_07":
                return new CardInfo_023_JA_07();
            case "024_JA_07":
                return new CardInfo_024_JA_07();
            case "025_JA_07":
                return new CardInfo_025_JA_07();
            case "026_JA_07":
                return new CardInfo_026_JA_07();
            case "027_JA_07":
                return new CardInfo_027_JA_07();
            case "028_JA_07":
                return new CardInfo_028_JA_07();
            case "029_JA_07":
                return new CardInfo_029_JA_07();
            case "030_JA_07":
                return new CardInfo_030_JA_07();
            case "031_JA_07":
                return new CardInfo_031_JA_07();
            case "032_JA_07":
                return new CardInfo_032_JA_07();
            case "033_JA_07":
                return new CardInfo_033_JA_07();
            case "034_JA_07":
                return new CardInfo_034_JA_07();
            case "035_JA_07":
                return new CardInfo_035_JA_07();
            case "036_JA_07":
                return new CardInfo_036_JA_07();
            case "037_JA_07":
                return new CardInfo_037_JA_07();
            case "038_JA_07":
                return new CardInfo_038_JA_07();
            case "039_JA_07":
                return new CardInfo_039_JA_07();
            case "040_JA_07":
                return new CardInfo_040_JA_07();
            case "041_JA_07":
                return new CardInfo_041_JA_07();
            case "042_JA_07":
                return new CardInfo_042_JA_07();
            case "043_JA_07":
                return new CardInfo_043_JA_07();
            case "044_JA_07":
                return new CardInfo_044_JA_07();
            case "045_JA_07":
                return new CardInfo_045_JA_07();
            case "046_JA_07":
                return new CardInfo_046_JA_07();
            case "047_JA_07":
                return new CardInfo_047_JA_07();
            case "048_JA_07":
                return new CardInfo_048_JA_07();
            case "049_JA_07":
                return new CardInfo_049_JA_07();
            case "050_JA_07":
                return new CardInfo_050_JA_07();
            case "051_JA_07":
                return new CardInfo_051_JA_07();
            case "052_JA_07":
                return new CardInfo_052_JA_07();
            case "053_JA_07":
                return new CardInfo_053_JA_07();
            case "054_JA_07":
                return new CardInfo_054_JA_07();
            case "055_JA_07":
                return new CardInfo_055_JA_07();
            case "056_JA_07":
                return new CardInfo_056_JA_07();
            case "057_JA_07":
                return new CardInfo_057_JA_07();
            case "058_JA_07":
                return new CardInfo_058_JA_07();
            case "059_JA_07":
                return new CardInfo_059_JA_07();
            case "060_JA_07":
                return new CardInfo_060_JA_07();
            case "061_JA_07":
                return new CardInfo_061_JA_07();
            case "062_JA_07":
                return new CardInfo_062_JA_07();
            case "063_JA_07":
                return new CardInfo_063_JA_07();
            case "064_JA_07":
                return new CardInfo_064_JA_07();
            case "065_JA_07":
                return new CardInfo_065_JA_07();
            case "066_JA_07":
                return new CardInfo_066_JA_07();
            case "067_JA_07":
                return new CardInfo_067_JA_07();
            case "068_JA_07":
                return new CardInfo_068_JA_07();
            case "069_JA_07":
                return new CardInfo_069_JA_07();
            case "070_JA_07":
                return new CardInfo_070_JA_07();
            case "071_JA_07":
                return new CardInfo_071_JA_07();
            case "072_JA_07":
                return new CardInfo_072_JA_07();
            case "073_JA_07":
                return new CardInfo_073_JA_07();
            case "074_JA_07":
                return new CardInfo_074_JA_07();
            case "075_JA_07":
                return new CardInfo_075_JA_07();
            case "076_JA_07":
                return new CardInfo_076_JA_07();
            case "077_JA_07":
                return new CardInfo_077_JA_07();
            case "078_JA_07":
                return new CardInfo_078_JA_07();
            case "079_JA_07":
                return new CardInfo_079_JA_07();
            case "080_JA_07":
                return new CardInfo_080_JA_07();
            case "081_JA_07":
                return new CardInfo_081_JA_07();
            case "082_JA_07":
                return new CardInfo_082_JA_07();
            case "083_JA_07":
                return new CardInfo_083_JA_07();
            case "084_JA_07":
                return new CardInfo_084_JA_07();
            case "085_JA_07":
                return new CardInfo_085_JA_07();
            case "086_JA_07":
                return new CardInfo_086_JA_07();
            case "087_JA_07":
                return new CardInfo_087_JA_07();
            case "088_JA_07":
                return new CardInfo_088_JA_07();
            case "089_JA_07":
                return new CardInfo_089_JA_07();
            case "090_JA_07":
                return new CardInfo_090_JA_07();
            case "091_JA_07":
                return new CardInfo_091_JA_07();
            case "092_JA_07":
                return new CardInfo_092_JA_07();
            case "093_JA_07":
                return new CardInfo_093_JA_07();
            case "094_JA_07":
                return new CardInfo_094_JA_07();
            case "095_JA_07":
                return new CardInfo_095_JA_07();
            case "096_JA_07":
                return new CardInfo_096_JA_07();
            case "097_JA_07":
                return new CardInfo_097_JA_07();
            case "098_JA_07":
                return new CardInfo_098_JA_07();
            case "099_JA_07":
                return new CardInfo_099_JA_07();
            case "100_JA_07":
                return new CardInfo_100_JA_07();
            case "101_JA_07":
                return new CardInfo_101_JA_07();
            case "102_JA_07":
                return new CardInfo_102_JA_07();
            case "103_JA_07":
                return new CardInfo_103_JA_07();
            case "104_JA_07":
                return new CardInfo_104_JA_07();
            case "105_JA_07":
                return new CardInfo_105_JA_07();
            case "106_JA_07":
                return new CardInfo_106_JA_07();
            case "107_JA_07":
                return new CardInfo_107_JA_07();
            case "108_JA_07":
                return new CardInfo_108_JA_07();
            case "109_JA_07":
                return new CardInfo_109_JA_07();
            case "110_JA_07":
                return new CardInfo_110_JA_07();
            case "111_JA_07":
                return new CardInfo_111_JA_07();
            case "112_JA_07":
                return new CardInfo_112_JA_07();
            case "113_JA_07":
                return new CardInfo_113_JA_07();
            case "114_JA_07":
                return new CardInfo_114_JA_07();
            case "115_JA_07":
                return new CardInfo_115_JA_07();
            case "116_JA_07":
                return new CardInfo_116_JA_07();
            case "117_JA_07":
                return new CardInfo_117_JA_07();
            case "118_JA_07":
                return new CardInfo_118_JA_07();
            case "119_JA_07":
                return new CardInfo_119_JA_07();
            case "120_JA_07":
                return new CardInfo_120_JA_07();
            case "121_JA_07":
                return new CardInfo_121_JA_07();
            case "122_JA_07":
                return new CardInfo_122_JA_07();
            case "123_JA_07":
                return new CardInfo_123_JA_07();
            case "124_JA_07":
                return new CardInfo_124_JA_07();
            case "125_JA_07":
                return new CardInfo_125_JA_07();
            case "126_JA_07":
                return new CardInfo_126_JA_07();
            case "127_JA_07":
                return new CardInfo_127_JA_07();
            case "128_JA_07":
                return new CardInfo_128_JA_07();
            case "129_JA_07":
                return new CardInfo_129_JA_07();
            case "130_JA_07":
                return new CardInfo_130_JA_07();
            case "131_JA_07":
                return new CardInfo_131_JA_07();
            case "132_JA_07":
                return new CardInfo_132_JA_07();
            case "133_JA_07":
                return new CardInfo_133_JA_07();
            case "134_JA_07":
                return new CardInfo_134_JA_07();
            case "135_JA_07":
                return new CardInfo_135_JA_07();
            case "136_JA_07":
                return new CardInfo_136_JA_07();
            case "137_JA_07":
                return new CardInfo_137_JA_07();
            case "138_JA_07":
                return new CardInfo_138_JA_07();
            case "139_JA_07":
                return new CardInfo_139_JA_07();
            case "140_JA_07":
                return new CardInfo_140_JA_07();
            case "141_JA_07":
                return new CardInfo_141_JA_07();
            case "142_JA_07":
                return new CardInfo_142_JA_07();
            case "143_JA_07":
                return new CardInfo_143_JA_07();
            case "144_JA_07":
                return new CardInfo_144_JA_07();
            case "145_JA_07":
                return new CardInfo_145_JA_07();
            case "146_JA_07":
                return new CardInfo_146_JA_07();
            case "147_JA_07":
                return new CardInfo_147_JA_07();
            case "148_JA_07":
                return new CardInfo_148_JA_07();
            case "149_JA_07":
                return new CardInfo_149_JA_07();
            case "150_JA_07":
                return new CardInfo_150_JA_07();
            case "151_JA_07":
                return new CardInfo_151_JA_07();
            case "152_JA_07":
                return new CardInfo_152_JA_07();
            case "153_JA_07":
                return new CardInfo_153_JA_07();
            case "154_JA_07":
                return new CardInfo_154_JA_07();
            case "155_JA_07":
                return new CardInfo_155_JA_07();
            case "156_JA_07":
                return new CardInfo_156_JA_07();
            case "157_JA_07":
                return new CardInfo_157_JA_07();
            case "158_JA_07":
                return new CardInfo_158_JA_07();
            case "159_JA_07":
                return new CardInfo_159_JA_07();
            case "160_JA_07":
                return new CardInfo_160_JA_07();
            case "161_JA_07":
                return new CardInfo_161_JA_07();
            case "162_JA_07":
                return new CardInfo_162_JA_07();
            case "163_JA_07":
                return new CardInfo_163_JA_07();
            case "164_JA_07":
                return new CardInfo_164_JA_07();
            case "165_JA_07":
                return new CardInfo_165_JA_07();
            case "166_JA_07":
                return new CardInfo_166_JA_07();
            case "167_JA_07":
                return new CardInfo_167_JA_07();
            case "168_JA_07":
                return new CardInfo_168_JA_07();
            case "169_JA_07":
                return new CardInfo_169_JA_07();
            case "170_JA_07":
                return new CardInfo_170_JA_07();
            case "171_JA_07":
                return new CardInfo_171_JA_07();
            case "172_JA_07":
                return new CardInfo_172_JA_07();
            case "173_JA_07":
                return new CardInfo_173_JA_07();
            case "174_JA_07":
                return new CardInfo_174_JA_07();
            case "175_JA_07":
                return new CardInfo_175_JA_07();
            case "176_JA_07":
                return new CardInfo_176_JA_07();
            case "177_JA_07":
                return new CardInfo_177_JA_07();
            case "178_JA_07":
                return new CardInfo_178_JA_07();
            case "179_JA_07":
                return new CardInfo_179_JA_07();
            case "180_JA_07":
                return new CardInfo_180_JA_07();
            case "181_JA_07":
                return new CardInfo_181_JA_07();
            case "182_JA_07":
                return new CardInfo_182_JA_07();
            case "183_JA_07":
                return new CardInfo_183_JA_07();
            case "184_JA_07":
                return new CardInfo_184_JA_07();
            case "185_JA_07":
                return new CardInfo_185_JA_07();
            case "186_JA_07":
                return new CardInfo_186_JA_07();
            case "187_JA_07":
                return new CardInfo_187_JA_07();
            case "188_JA_07":
                return new CardInfo_188_JA_07();
            case "189_JA_07":
                return new CardInfo_189_JA_07();
            case "190_JA_07":
                return new CardInfo_190_JA_07();
            case "191_JA_07":
                return new CardInfo_191_JA_07();
            case "192_JA_07":
                return new CardInfo_192_JA_07();
            case "193_JA_07":
                return new CardInfo_193_JA_07();
            case "194_JA_07":
                return new CardInfo_194_JA_07();
            case "195_JA_07":
                return new CardInfo_195_JA_07();
            case "196_JA_07":
                return new CardInfo_196_JA_07();
            case "197_JA_07":
                return new CardInfo_197_JA_07();
            case "198_JA_07":
                return new CardInfo_198_JA_07();
            case "199_JA_07":
                return new CardInfo_199_JA_07();
            case "200_JA_07":
                return new CardInfo_200_JA_07();
            case "201_JA_07":
                return new CardInfo_201_JA_07();
            case "202_JA_07":
                return new CardInfo_202_JA_07();
            case "203_JA_07":
                return new CardInfo_203_JA_07();
            case "204_JA_07":
                return new CardInfo_204_JA_07();
            case "205_JA_07":
                return new CardInfo_205_JA_07();
            case "206_JA_07":
                return new CardInfo_206_JA_07();
            case "207_JA_07":
                return new CardInfo_207_JA_07();
            case "208_JA_07":
                return new CardInfo_208_JA_07();
            case "209_JA_07":
                return new CardInfo_209_JA_07();
            case "210_JA_07":
                return new CardInfo_210_JA_07();
            case "211_JA_07":
                return new CardInfo_211_JA_07();
            case "212_JA_07":
                return new CardInfo_212_JA_07();
            case "213_JA_07":
                return new CardInfo_213_JA_07();
            case "214_JA_07":
                return new CardInfo_214_JA_07();
            case "215_JA_07":
                return new CardInfo_215_JA_07();
            case "216_JA_07":
                return new CardInfo_216_JA_07();
            case "217_JA_07":
                return new CardInfo_217_JA_07();
            case "218_JA_07":
                return new CardInfo_218_JA_07();
            case "219_JA_07":
                return new CardInfo_219_JA_07();
            case "220_JA_07":
                return new CardInfo_220_JA_07();
            case "221_JA_07":
                return new CardInfo_221_JA_07();
            case "222_JA_07":
                return new CardInfo_222_JA_07();
        }
        switch (paramater)
        {
            case "001_JA_08":
                return new CardInfo_001_JA_08();
            case "002_JA_08":
                return new CardInfo_002_JA_08();
            case "003_JA_08":
                return new CardInfo_003_JA_08();
            case "004_JA_08":
                return new CardInfo_004_JA_08();
            case "005_JA_08":
                return new CardInfo_005_JA_08();
            case "006_JA_08":
                return new CardInfo_006_JA_08();
            case "007_JA_08":
                return new CardInfo_007_JA_08();
            case "008_JA_08":
                return new CardInfo_008_JA_08();
            case "009_JA_08":
                return new CardInfo_009_JA_08();
            case "010_JA_08":
                return new CardInfo_010_JA_08();
            case "011_JA_08":
                return new CardInfo_011_JA_08();
            case "012_JA_08":
                return new CardInfo_012_JA_08();
            case "013_JA_08":
                return new CardInfo_013_JA_08();
            case "014_JA_08":
                return new CardInfo_014_JA_08();
            case "015_JA_08":
                return new CardInfo_015_JA_08();
            case "016_JA_08":
                return new CardInfo_016_JA_08();
            case "017_JA_08":
                return new CardInfo_017_JA_08();
            case "018_JA_08":
                return new CardInfo_018_JA_08();
            case "019_JA_08":
                return new CardInfo_019_JA_08();
            case "020_JA_08":
                return new CardInfo_020_JA_08();
            case "021_JA_08":
                return new CardInfo_021_JA_08();
            case "022_JA_08":
                return new CardInfo_022_JA_08();
            case "023_JA_08":
                return new CardInfo_023_JA_08();
            case "024_JA_08":
                return new CardInfo_024_JA_08();
            case "025_JA_08":
                return new CardInfo_025_JA_08();
            case "026_JA_08":
                return new CardInfo_026_JA_08();
            case "027_JA_08":
                return new CardInfo_027_JA_08();
            case "028_JA_08":
                return new CardInfo_028_JA_08();
            case "029_JA_08":
                return new CardInfo_029_JA_08();
            case "030_JA_08":
                return new CardInfo_030_JA_08();
            case "031_JA_08":
                return new CardInfo_031_JA_08();
            case "032_JA_08":
                return new CardInfo_032_JA_08();
            case "033_JA_08":
                return new CardInfo_033_JA_08();
            case "034_JA_08":
                return new CardInfo_034_JA_08();
            case "035_JA_08":
                return new CardInfo_035_JA_08();
            case "036_JA_08":
                return new CardInfo_036_JA_08();
            case "037_JA_08":
                return new CardInfo_037_JA_08();
            case "038_JA_08":
                return new CardInfo_038_JA_08();
            case "039_JA_08":
                return new CardInfo_039_JA_08();
            case "040_JA_08":
                return new CardInfo_040_JA_08();
            case "041_JA_08":
                return new CardInfo_041_JA_08();
            case "042_JA_08":
                return new CardInfo_042_JA_08();
            case "043_JA_08":
                return new CardInfo_043_JA_08();
            case "044_JA_08":
                return new CardInfo_044_JA_08();
            case "045_JA_08":
                return new CardInfo_045_JA_08();
            case "046_JA_08":
                return new CardInfo_046_JA_08();
            case "047_JA_08":
                return new CardInfo_047_JA_08();
            case "048_JA_08":
                return new CardInfo_048_JA_08();
            case "049_JA_08":
                return new CardInfo_049_JA_08();
            case "050_JA_08":
                return new CardInfo_050_JA_08();
            case "051_JA_08":
                return new CardInfo_051_JA_08();
            case "052_JA_08":
                return new CardInfo_052_JA_08();
            case "053_JA_08":
                return new CardInfo_053_JA_08();
            case "054_JA_08":
                return new CardInfo_054_JA_08();
            case "055_JA_08":
                return new CardInfo_055_JA_08();
            case "056_JA_08":
                return new CardInfo_056_JA_08();
            case "057_JA_08":
                return new CardInfo_057_JA_08();
            case "058_JA_08":
                return new CardInfo_058_JA_08();
            case "059_JA_08":
                return new CardInfo_059_JA_08();
            case "060_JA_08":
                return new CardInfo_060_JA_08();
            case "061_JA_08":
                return new CardInfo_061_JA_08();
            case "062_JA_08":
                return new CardInfo_062_JA_08();
            case "063_JA_08":
                return new CardInfo_063_JA_08();
            case "064_JA_08":
                return new CardInfo_064_JA_08();
            case "065_JA_08":
                return new CardInfo_065_JA_08();
            case "066_JA_08":
                return new CardInfo_066_JA_08();
            case "067_JA_08":
                return new CardInfo_067_JA_08();
            case "068_JA_08":
                return new CardInfo_068_JA_08();
            case "069_JA_08":
                return new CardInfo_069_JA_08();
            case "070_JA_08":
                return new CardInfo_070_JA_08();
            case "071_JA_08":
                return new CardInfo_071_JA_08();
            case "072_JA_08":
                return new CardInfo_072_JA_08();
            case "073_JA_08":
                return new CardInfo_073_JA_08();
            case "074_JA_08":
                return new CardInfo_074_JA_08();
            case "075_JA_08":
                return new CardInfo_075_JA_08();
            case "076_JA_08":
                return new CardInfo_076_JA_08();
            case "077_JA_08":
                return new CardInfo_077_JA_08();
            case "078_JA_08":
                return new CardInfo_078_JA_08();
            case "079_JA_08":
                return new CardInfo_079_JA_08();
            case "080_JA_08":
                return new CardInfo_080_JA_08();
            case "081_JA_08":
                return new CardInfo_081_JA_08();
            case "082_JA_08":
                return new CardInfo_082_JA_08();
            case "083_JA_08":
                return new CardInfo_083_JA_08();
            case "084_JA_08":
                return new CardInfo_084_JA_08();
            case "085_JA_08":
                return new CardInfo_085_JA_08();
            case "086_JA_08":
                return new CardInfo_086_JA_08();
            case "087_JA_08":
                return new CardInfo_087_JA_08();
            case "088_JA_08":
                return new CardInfo_088_JA_08();
            case "089_JA_08":
                return new CardInfo_089_JA_08();
            case "090_JA_08":
                return new CardInfo_090_JA_08();
            case "091_JA_08":
                return new CardInfo_091_JA_08();
            case "092_JA_08":
                return new CardInfo_092_JA_08();
            case "093_JA_08":
                return new CardInfo_093_JA_08();
            case "094_JA_08":
                return new CardInfo_094_JA_08();
            case "095_JA_08":
                return new CardInfo_095_JA_08();
            case "096_JA_08":
                return new CardInfo_096_JA_08();
            case "097_JA_08":
                return new CardInfo_097_JA_08();
            case "098_JA_08":
                return new CardInfo_098_JA_08();
            case "099_JA_08":
                return new CardInfo_099_JA_08();
            case "100_JA_08":
                return new CardInfo_100_JA_08();
            case "101_JA_08":
                return new CardInfo_101_JA_08();
            case "102_JA_08":
                return new CardInfo_102_JA_08();
            case "103_JA_08":
                return new CardInfo_103_JA_08();
            case "104_JA_08":
                return new CardInfo_104_JA_08();
            case "105_JA_08":
                return new CardInfo_105_JA_08();
            case "106_JA_08":
                return new CardInfo_106_JA_08();
            case "107_JA_08":
                return new CardInfo_107_JA_08();
            case "108_JA_08":
                return new CardInfo_108_JA_08();
            case "109_JA_08":
                return new CardInfo_109_JA_08();
            case "110_JA_08":
                return new CardInfo_110_JA_08();
            case "111_JA_08":
                return new CardInfo_111_JA_08();
            case "112_JA_08":
                return new CardInfo_112_JA_08();
            case "113_JA_08":
                return new CardInfo_113_JA_08();
            case "114_JA_08":
                return new CardInfo_114_JA_08();
            case "115_JA_08":
                return new CardInfo_115_JA_08();
            case "116_JA_08":
                return new CardInfo_116_JA_08();
            case "117_JA_08":
                return new CardInfo_117_JA_08();
            case "118_JA_08":
                return new CardInfo_118_JA_08();
            case "119_JA_08":
                return new CardInfo_119_JA_08();
            case "120_JA_08":
                return new CardInfo_120_JA_08();
            case "121_JA_08":
                return new CardInfo_121_JA_08();
            case "122_JA_08":
                return new CardInfo_122_JA_08();
            case "123_JA_08":
                return new CardInfo_123_JA_08();
            case "124_JA_08":
                return new CardInfo_124_JA_08();
            case "125_JA_08":
                return new CardInfo_125_JA_08();
            case "126_JA_08":
                return new CardInfo_126_JA_08();
            case "127_JA_08":
                return new CardInfo_127_JA_08();
            case "128_JA_08":
                return new CardInfo_128_JA_08();
            case "129_JA_08":
                return new CardInfo_129_JA_08();
            case "130_JA_08":
                return new CardInfo_130_JA_08();
            case "131_JA_08":
                return new CardInfo_131_JA_08();
            case "132_JA_08":
                return new CardInfo_132_JA_08();
            case "133_JA_08":
                return new CardInfo_133_JA_08();
            case "134_JA_08":
                return new CardInfo_134_JA_08();
            case "135_JA_08":
                return new CardInfo_135_JA_08();
            case "136_JA_08":
                return new CardInfo_136_JA_08();
            case "137_JA_08":
                return new CardInfo_137_JA_08();
            case "138_JA_08":
                return new CardInfo_138_JA_08();
            case "139_JA_08":
                return new CardInfo_139_JA_08();
            case "140_JA_08":
                return new CardInfo_140_JA_08();
            case "141_JA_08":
                return new CardInfo_141_JA_08();
            case "142_JA_08":
                return new CardInfo_142_JA_08();
            case "143_JA_08":
                return new CardInfo_143_JA_08();
            case "144_JA_08":
                return new CardInfo_144_JA_08();
            case "145_JA_08":
                return new CardInfo_145_JA_08();
            case "146_JA_08":
                return new CardInfo_146_JA_08();
            case "147_JA_08":
                return new CardInfo_147_JA_08();
            case "148_JA_08":
                return new CardInfo_148_JA_08();
            case "149_JA_08":
                return new CardInfo_149_JA_08();
            case "150_JA_08":
                return new CardInfo_150_JA_08();
            case "151_JA_08":
                return new CardInfo_151_JA_08();
            case "152_JA_08":
                return new CardInfo_152_JA_08();
            case "153_JA_08":
                return new CardInfo_153_JA_08();
            case "154_JA_08":
                return new CardInfo_154_JA_08();
            case "155_JA_08":
                return new CardInfo_155_JA_08();
            case "156_JA_08":
                return new CardInfo_156_JA_08();
            case "157_JA_08":
                return new CardInfo_157_JA_08();
            case "158_JA_08":
                return new CardInfo_158_JA_08();
            case "159_JA_08":
                return new CardInfo_159_JA_08();
            case "160_JA_08":
                return new CardInfo_160_JA_08();
            case "161_JA_08":
                return new CardInfo_161_JA_08();
            case "162_JA_08":
                return new CardInfo_162_JA_08();
            case "163_JA_08":
                return new CardInfo_163_JA_08();
            case "164_JA_08":
                return new CardInfo_164_JA_08();
            case "165_JA_08":
                return new CardInfo_165_JA_08();
            case "166_JA_08":
                return new CardInfo_166_JA_08();
            case "167_JA_08":
                return new CardInfo_167_JA_08();
            case "168_JA_08":
                return new CardInfo_168_JA_08();
            case "169_JA_08":
                return new CardInfo_169_JA_08();
            case "170_JA_08":
                return new CardInfo_170_JA_08();
            case "171_JA_08":
                return new CardInfo_171_JA_08();
            case "172_JA_08":
                return new CardInfo_172_JA_08();
            case "173_JA_08":
                return new CardInfo_173_JA_08();
            case "174_JA_08":
                return new CardInfo_174_JA_08();
            case "175_JA_08":
                return new CardInfo_175_JA_08();
            case "176_JA_08":
                return new CardInfo_176_JA_08();
            case "177_JA_08":
                return new CardInfo_177_JA_08();
            case "178_JA_08":
                return new CardInfo_178_JA_08();
            case "179_JA_08":
                return new CardInfo_179_JA_08();
            case "180_JA_08":
                return new CardInfo_180_JA_08();
            case "181_JA_08":
                return new CardInfo_181_JA_08();
            case "182_JA_08":
                return new CardInfo_182_JA_08();
            case "183_JA_08":
                return new CardInfo_183_JA_08();
            case "184_JA_08":
                return new CardInfo_184_JA_08();
            case "185_JA_08":
                return new CardInfo_185_JA_08();
            case "186_JA_08":
                return new CardInfo_186_JA_08();
            case "187_JA_08":
                return new CardInfo_187_JA_08();
            case "188_JA_08":
                return new CardInfo_188_JA_08();
            case "189_JA_08":
                return new CardInfo_189_JA_08();
            case "190_JA_08":
                return new CardInfo_190_JA_08();
            case "191_JA_08":
                return new CardInfo_191_JA_08();
            case "192_JA_08":
                return new CardInfo_192_JA_08();
            case "193_JA_08":
                return new CardInfo_193_JA_08();
            case "194_JA_08":
                return new CardInfo_194_JA_08();
            case "195_JA_08":
                return new CardInfo_195_JA_08();
            case "196_JA_08":
                return new CardInfo_196_JA_08();
            case "197_JA_08":
                return new CardInfo_197_JA_08();
            case "198_JA_08":
                return new CardInfo_198_JA_08();
            case "199_JA_08":
                return new CardInfo_199_JA_08();
            case "200_JA_08":
                return new CardInfo_200_JA_08();
            case "201_JA_08":
                return new CardInfo_201_JA_08();
            case "202_JA_08":
                return new CardInfo_202_JA_08();
            case "203_JA_08":
                return new CardInfo_203_JA_08();
            case "204_JA_08":
                return new CardInfo_204_JA_08();
            case "205_JA_08":
                return new CardInfo_205_JA_08();
            case "206_JA_08":
                return new CardInfo_206_JA_08();
            case "207_JA_08":
                return new CardInfo_207_JA_08();
            case "208_JA_08":
                return new CardInfo_208_JA_08();
            case "209_JA_08":
                return new CardInfo_209_JA_08();
            case "210_JA_08":
                return new CardInfo_210_JA_08();
            case "211_JA_08":
                return new CardInfo_211_JA_08();
            case "212_JA_08":
                return new CardInfo_212_JA_08();
            case "213_JA_08":
                return new CardInfo_213_JA_08();
            case "214_JA_08":
                return new CardInfo_214_JA_08();
            case "215_JA_08":
                return new CardInfo_215_JA_08();
            case "216_JA_08":
                return new CardInfo_216_JA_08();
            case "217_JA_08":
                return new CardInfo_217_JA_08();
            case "218_JA_08":
                return new CardInfo_218_JA_08();
            case "219_JA_08":
                return new CardInfo_219_JA_08();
            case "220_JA_08":
                return new CardInfo_220_JA_08();
            case "221_JA_08":
                return new CardInfo_221_JA_08();
            case "222_JA_08":
                return new CardInfo_222_JA_08();
        }
        switch (paramater)
        {
            case "001_JA_09":
                return new CardInfo_001_JA_09();
            case "004_JA_09":
                return new CardInfo_004_JA_09();
            case "006_JA_09":
                return new CardInfo_006_JA_09();
            case "026_JA_09":
                return new CardInfo_026_JA_09();
            case "045_JA_09":
                return new CardInfo_045_JA_09();
            case "046_JA_09":
                return new CardInfo_046_JA_09();
            case "047_JA_09":
                return new CardInfo_047_JA_09();
            case "064_JA_09":
                return new CardInfo_064_JA_09();
            case "076_JA_09":
                return new CardInfo_076_JA_09();
            case "094_JA_09":
                return new CardInfo_094_JA_09();
            case "100_JA_09":
                return new CardInfo_100_JA_09();
            case "109_JA_09":
                return new CardInfo_109_JA_09();
            case "110_JA_09":
                return new CardInfo_110_JA_09();
            case "111_JA_09":
                return new CardInfo_111_JA_09();
            case "117_JA_09":
                return new CardInfo_117_JA_09();
            case "142_JA_09":
                return new CardInfo_142_JA_09();
            case "178_JA_09":
                return new CardInfo_178_JA_09();
            case "205_JA_09":
                return new CardInfo_205_JA_09();
            case "206_JA_09":
                return new CardInfo_206_JA_09();
            case "209_JA_09":
                return new CardInfo_209_JA_09();
            case "210_JA_09":
                return new CardInfo_210_JA_09();
            case "212_JA_09":
                return new CardInfo_212_JA_09();
            case "213_JA_09":
                return new CardInfo_213_JA_09();
            case "215_JA_09":
                return new CardInfo_215_JA_09();
            case "218_JA_09":
                return new CardInfo_218_JA_09();
            case "222_JA_09":
                return new CardInfo_222_JA_09();
            case "224_JA_09":
                return new CardInfo_224_JA_09();
            case "225_JA_09":
                return new CardInfo_225_JA_09();
            case "228_JA_09":
                return new CardInfo_228_JA_09();
            case "229_JA_09":
                return new CardInfo_229_JA_09();
            case "231_JA_09":
                return new CardInfo_231_JA_09();
            case "233_JA_09":
                return new CardInfo_233_JA_09();
            case "235_JA_09":
                return new CardInfo_235_JA_09();
            case "237_JA_09":
                return new CardInfo_237_JA_09();
            case "240_JA_09":
                return new CardInfo_240_JA_09();
            case "242_JA_09":
                return new CardInfo_242_JA_09();
        }
        switch (paramater)
        {
            case "005_JA_09":
                return new CardInfo_005_JA_09();
            case "044_JA_09":
                return new CardInfo_044_JA_09();
            case "074_JA_09":
                return new CardInfo_074_JA_09();
            case "075_JA_09":
                return new CardInfo_075_JA_09();
            case "077_JA_09":
                return new CardInfo_077_JA_09();
            case "078_JA_09":
                return new CardInfo_078_JA_09();
            case "112_JA_09":
                return new CardInfo_112_JA_09();
            case "113_JA_09":
                return new CardInfo_113_JA_09();
            case "114_JA_09":
                return new CardInfo_114_JA_09();
            case "130_JA_09":
                return new CardInfo_130_JA_09();
            case "141_JA_09":
                return new CardInfo_141_JA_09();
            case "143_JA_09":
                return new CardInfo_143_JA_09();
            case "173_JA_09":
                return new CardInfo_173_JA_09();
            case "174_JA_09":
                return new CardInfo_174_JA_09();
            case "175_JA_09":
                return new CardInfo_175_JA_09();
            case "176_JA_09":
                return new CardInfo_176_JA_09();
            case "207_JA_09":
                return new CardInfo_207_JA_09();
            case "208_JA_09":
                return new CardInfo_208_JA_09();
            case "211_JA_09":
                return new CardInfo_211_JA_09();
            case "214_JA_09":
                return new CardInfo_214_JA_09();
            case "216_JA_09":
                return new CardInfo_216_JA_09();
            case "217_JA_09":
                return new CardInfo_217_JA_09();
            case "219_JA_09":
                return new CardInfo_219_JA_09();
            case "220_JA_09":
                return new CardInfo_220_JA_09();
            case "221_JA_09":
                return new CardInfo_221_JA_09();
            case "223_JA_09":
                return new CardInfo_223_JA_09();
            case "226_JA_09":
                return new CardInfo_226_JA_09();
            case "227_JA_09":
                return new CardInfo_227_JA_09();
            case "230_JA_09":
                return new CardInfo_230_JA_09();
            case "232_JA_09":
                return new CardInfo_232_JA_09();
            case "234_JA_09":
                return new CardInfo_234_JA_09();
            case "236_JA_09":
                return new CardInfo_236_JA_09();
            case "238_JA_09":
                return new CardInfo_238_JA_09();
            case "239_JA_09":
                return new CardInfo_239_JA_09();
            case "241_JA_09":
                return new CardInfo_241_JA_09();
        }
        switch (paramater)
        {
            case "005_JA_10":
                return new CardInfo_005_JA_10();
            case "007_JA_10":
                return new CardInfo_007_JA_10();
            case "014_JA_10":
                return new CardInfo_014_JA_10();
            case "015_JA_10":
                return new CardInfo_015_JA_10();
            case "021_JA_10":
                return new CardInfo_021_JA_10();
            case "024_JA_10":
                return new CardInfo_024_JA_10();
            case "025_JA_10":
                return new CardInfo_025_JA_10();
            case "026_JA_10":
                return new CardInfo_026_JA_10();
            case "028_JA_10":
                return new CardInfo_028_JA_10();
            case "029_JA_10":
                return new CardInfo_029_JA_10();
            case "032_JA_10":
                return new CardInfo_032_JA_10();
            case "034_JA_10":
                return new CardInfo_034_JA_10();
            case "035_JA_10":
                return new CardInfo_035_JA_10();
            case "036_JA_10":
                return new CardInfo_036_JA_10();
            case "037_JA_10":
                return new CardInfo_037_JA_10();
            case "038_JA_10":
                return new CardInfo_038_JA_10();
            case "039_JA_10":
                return new CardInfo_039_JA_10();
            case "043_JA_10":
                return new CardInfo_043_JA_10();
            case "049_JA_10":
                return new CardInfo_049_JA_10();
            case "050_JA_10":
                return new CardInfo_050_JA_10();
            case "051_JA_10":
                return new CardInfo_051_JA_10();
            case "061_JA_10":
                return new CardInfo_061_JA_10();
            case "063_JA_10":
                return new CardInfo_063_JA_10();
            case "070_JA_10":
                return new CardInfo_070_JA_10();
            case "071_JA_10":
                return new CardInfo_071_JA_10();
            case "074_JA_10":
                return new CardInfo_074_JA_10();
            case "075_JA_10":
                return new CardInfo_075_JA_10();
            case "077_JA_10":
                return new CardInfo_077_JA_10();
            case "078_JA_10":
                return new CardInfo_078_JA_10();
            case "079_JA_10":
                return new CardInfo_079_JA_10();
            case "082_JA_10":
                return new CardInfo_082_JA_10();
            case "083_JA_10":
                return new CardInfo_083_JA_10();
            case "087_JA_10":
                return new CardInfo_087_JA_10();
            case "089_JA_10":
                return new CardInfo_089_JA_10();
            case "097_JA_10":
                return new CardInfo_097_JA_10();
            case "098_JA_10":
                return new CardInfo_098_JA_10();
            case "100_JA_10":
                return new CardInfo_100_JA_10();
            case "102_JA_10":
                return new CardInfo_102_JA_10();
            case "103_JA_10":
                return new CardInfo_103_JA_10();
            case "110_JA_10":
                return new CardInfo_110_JA_10();
            case "111_JA_10":
                return new CardInfo_111_JA_10();
            case "114_JA_10":
                return new CardInfo_114_JA_10();
            case "118_JA_10":
                return new CardInfo_118_JA_10();
            case "119_JA_10":
                return new CardInfo_119_JA_10();
            case "120_JA_10":
                return new CardInfo_120_JA_10();
            case "122_JA_10":
                return new CardInfo_122_JA_10();
            case "129_JA_10":
                return new CardInfo_129_JA_10();
            case "133_JA_10":
                return new CardInfo_133_JA_10();
            case "137_JA_10":
                return new CardInfo_137_JA_10();
            case "138_JA_10":
                return new CardInfo_138_JA_10();
            case "141_JA_10":
                return new CardInfo_141_JA_10();
            case "146_JA_10":
                return new CardInfo_146_JA_10();
            case "150_JA_10":
                return new CardInfo_150_JA_10();
            case "154_JA_10":
                return new CardInfo_154_JA_10();
            case "155_JA_10":
                return new CardInfo_155_JA_10();
            case "156_JA_10":
                return new CardInfo_156_JA_10();
            case "157_JA_10":
                return new CardInfo_157_JA_10();
            case "160_JA_10":
                return new CardInfo_160_JA_10();
            case "161_JA_10":
                return new CardInfo_161_JA_10();
            case "162_JA_10":
                return new CardInfo_162_JA_10();
            case "163_JA_10":
                return new CardInfo_163_JA_10();
            case "165_JA_10":
                return new CardInfo_165_JA_10();
            case "166_JA_10":
                return new CardInfo_166_JA_10();
            case "169_JA_10":
                return new CardInfo_169_JA_10();
            case "170_JA_10":
                return new CardInfo_170_JA_10();
            case "172_JA_10":
                return new CardInfo_172_JA_10();
            case "173_JA_10":
                return new CardInfo_173_JA_10();
            case "174_JA_10":
                return new CardInfo_174_JA_10();
            case "175_JA_10":
                return new CardInfo_175_JA_10();
            case "176_JA_10":
                return new CardInfo_176_JA_10();
            case "178_JA_10":
                return new CardInfo_178_JA_10();
            case "179_JA_10":
                return new CardInfo_179_JA_10();
            case "180_JA_10":
                return new CardInfo_180_JA_10();
            case "181_JA_10":
                return new CardInfo_181_JA_10();
            case "183_JA_10":
                return new CardInfo_183_JA_10();
            case "185_JA_10":
                return new CardInfo_185_JA_10();
            case "187_JA_10":
                return new CardInfo_187_JA_10();
            case "188_JA_10":
                return new CardInfo_188_JA_10();
            case "190_JA_10":
                return new CardInfo_190_JA_10();
            case "194_JA_10":
                return new CardInfo_194_JA_10();
            case "196_JA_10":
                return new CardInfo_196_JA_10();
            case "199_JA_10":
                return new CardInfo_199_JA_10();
            case "200_JA_10":
                return new CardInfo_200_JA_10();
            case "202_JA_10":
                return new CardInfo_202_JA_10();
            case "203_JA_10":
                return new CardInfo_203_JA_10();
            case "205_JA_10":
                return new CardInfo_205_JA_10();
            case "207_JA_10":
                return new CardInfo_207_JA_10();
            case "208_JA_10":
                return new CardInfo_208_JA_10();
            case "210_JA_10":
                return new CardInfo_210_JA_10();
            case "212_JA_10":
                return new CardInfo_212_JA_10();
            case "214_JA_10":
                return new CardInfo_214_JA_10();
            case "217_JA_10":
                return new CardInfo_217_JA_10();
            case "220_JA_10":
                return new CardInfo_220_JA_10();
            case "223_JA_10":
                return new CardInfo_223_JA_10();
            case "225_JA_10":
                return new CardInfo_225_JA_10();
            case "226_JA_10":
                return new CardInfo_226_JA_10();
            case "234_JA_10":
                return new CardInfo_234_JA_10();
            case "235_JA_10":
                return new CardInfo_235_JA_10();
            case "236_JA_10":
                return new CardInfo_236_JA_10();
            case "238_JA_10":
                return new CardInfo_238_JA_10();
            case "239_JA_10":
                return new CardInfo_239_JA_10();
        }
        switch (paramater)
        {
            case "001_JA_11":
                return new CardInfo_001_JA_11();
            case "004_JA_11":
                return new CardInfo_004_JA_11();
            case "006_JA_11":
                return new CardInfo_006_JA_11();
            case "008_JA_11":
                return new CardInfo_008_JA_11();
            case "010_JA_11":
                return new CardInfo_010_JA_11();
            case "011_JA_11":
                return new CardInfo_011_JA_11();
            case "013_JA_11":
                return new CardInfo_013_JA_11();
            case "015_JA_11":
                return new CardInfo_015_JA_11();
            case "016_JA_11":
                return new CardInfo_016_JA_11();
            case "022_JA_11":
                return new CardInfo_022_JA_11();
            case "023_JA_11":
                return new CardInfo_023_JA_11();
            case "026_JA_11":
                return new CardInfo_026_JA_11();
            case "027_JA_11":
                return new CardInfo_027_JA_11();
            case "028_JA_11":
                return new CardInfo_028_JA_11();
            case "031_JA_11":
                return new CardInfo_031_JA_11();
            case "033_JA_11":
                return new CardInfo_033_JA_11();
            case "034_JA_11":
                return new CardInfo_034_JA_11();
            case "038_JA_11":
                return new CardInfo_038_JA_11();
            case "039_JA_11":
                return new CardInfo_039_JA_11();
            case "040_JA_11":
                return new CardInfo_040_JA_11();
            case "042_JA_11":
                return new CardInfo_042_JA_11();
            case "043_JA_11":
                return new CardInfo_043_JA_11();
            case "044_JA_11":
                return new CardInfo_044_JA_11();
            case "046_JA_11":
                return new CardInfo_046_JA_11();
            case "047_JA_11":
                return new CardInfo_047_JA_11();
            case "048_JA_11":
                return new CardInfo_048_JA_11();
            case "050_JA_11":
                return new CardInfo_050_JA_11();
            case "051_JA_11":
                return new CardInfo_051_JA_11();
            case "052_JA_11":
                return new CardInfo_052_JA_11();
            case "059_JA_11":
                return new CardInfo_059_JA_11();
            case "064_JA_11":
                return new CardInfo_064_JA_11();
            case "065_JA_11":
                return new CardInfo_065_JA_11();
            case "066_JA_11":
                return new CardInfo_066_JA_11();
            case "068_JA_11":
                return new CardInfo_068_JA_11();
            case "071_JA_11":
                return new CardInfo_071_JA_11();
            case "072_JA_11":
                return new CardInfo_072_JA_11();
            case "079_JA_11":
                return new CardInfo_079_JA_11();
            case "080_JA_11":
                return new CardInfo_080_JA_11();
            case "084_JA_11":
                return new CardInfo_084_JA_11();
            case "085_JA_11":
                return new CardInfo_085_JA_11();
            case "086_JA_11":
                return new CardInfo_086_JA_11();
            case "087_JA_11":
                return new CardInfo_087_JA_11();
            case "089_JA_11":
                return new CardInfo_089_JA_11();
            case "090_JA_11":
                return new CardInfo_090_JA_11();
            case "091_JA_11":
                return new CardInfo_091_JA_11();
            case "092_JA_11":
                return new CardInfo_092_JA_11();
            case "097_JA_11":
                return new CardInfo_097_JA_11();
            case "100_JA_11":
                return new CardInfo_100_JA_11();
            case "102_JA_11":
                return new CardInfo_102_JA_11();
            case "106_JA_11":
                return new CardInfo_106_JA_11();
            case "108_JA_11":
                return new CardInfo_108_JA_11();
            case "111_JA_11":
                return new CardInfo_111_JA_11();
            case "112_JA_11":
                return new CardInfo_112_JA_11();
            case "113_JA_11":
                return new CardInfo_113_JA_11();
            case "114_JA_11":
                return new CardInfo_114_JA_11();
            case "115_JA_11":
                return new CardInfo_115_JA_11();
            case "116_JA_11":
                return new CardInfo_116_JA_11();
            case "119_JA_11":
                return new CardInfo_119_JA_11();
            case "121_JA_11":
                return new CardInfo_121_JA_11();
            case "124_JA_11":
                return new CardInfo_124_JA_11();
            case "127_JA_11":
                return new CardInfo_127_JA_11();
            case "133_JA_11":
                return new CardInfo_133_JA_11();
            case "136_JA_11":
                return new CardInfo_136_JA_11();
            case "139_JA_11":
                return new CardInfo_139_JA_11();
            case "142_JA_11":
                return new CardInfo_142_JA_11();
            case "143_JA_11":
                return new CardInfo_143_JA_11();
            case "145_JA_11":
                return new CardInfo_145_JA_11();
            case "147_JA_11":
                return new CardInfo_147_JA_11();
            case "149_JA_11":
                return new CardInfo_149_JA_11();
            case "150_JA_11":
                return new CardInfo_150_JA_11();
            case "153_JA_11":
                return new CardInfo_153_JA_11();
            case "155_JA_11":
                return new CardInfo_155_JA_11();
            case "158_JA_11":
                return new CardInfo_158_JA_11();
            case "161_JA_11":
                return new CardInfo_161_JA_11();
            case "166_JA_11":
                return new CardInfo_166_JA_11();
            case "168_JA_11":
                return new CardInfo_168_JA_11();
            case "169_JA_11":
                return new CardInfo_169_JA_11();
            case "170_JA_11":
                return new CardInfo_170_JA_11();
            case "172_JA_11":
                return new CardInfo_172_JA_11();
            case "174_JA_11":
                return new CardInfo_174_JA_11();
            case "177_JA_11":
                return new CardInfo_177_JA_11();
            case "179_JA_11":
                return new CardInfo_179_JA_11();
            case "181_JA_11":
                return new CardInfo_181_JA_11();
            case "182_JA_11":
                return new CardInfo_182_JA_11();
            case "187_JA_11":
                return new CardInfo_187_JA_11();
            case "188_JA_11":
                return new CardInfo_188_JA_11();
            case "192_JA_11":
                return new CardInfo_192_JA_11();
            case "193_JA_11":
                return new CardInfo_193_JA_11();
            case "194_JA_11":
                return new CardInfo_194_JA_11();
            case "196_JA_11":
                return new CardInfo_196_JA_11();
            case "197_JA_11":
                return new CardInfo_197_JA_11();
            case "199_JA_11":
                return new CardInfo_199_JA_11();
            case "201_JA_11":
                return new CardInfo_201_JA_11();
            case "202_JA_11":
                return new CardInfo_202_JA_11();
            case "204_JA_11":
                return new CardInfo_204_JA_11();
            case "206_JA_11":
                return new CardInfo_206_JA_11();
            case "207_JA_11":
                return new CardInfo_207_JA_11();
            case "209_JA_11":
                return new CardInfo_209_JA_11();
            case "215_JA_11":
                return new CardInfo_215_JA_11();
            case "216_JA_11":
                return new CardInfo_216_JA_11();
            case "221_JA_11":
                return new CardInfo_221_JA_11();
            case "223_JA_11":
                return new CardInfo_223_JA_11();
            case "227_JA_11":
                return new CardInfo_227_JA_11();
            case "228_JA_11":
                return new CardInfo_228_JA_11();
            case "230_JA_11":
                return new CardInfo_230_JA_11();
            case "233_JA_11":
                return new CardInfo_233_JA_11();
            case "236_JA_11":
                return new CardInfo_236_JA_11();
            case "239_JA_11":
                return new CardInfo_239_JA_11();
            case "241_JA_11":
                return new CardInfo_241_JA_11();
            case "242_JA_11":
                return new CardInfo_242_JA_11();
        }
        switch (paramater)
        {
            case "001_JA_12":
                return new CardInfo_001_JA_12();
            case "002_JA_12":
                return new CardInfo_002_JA_12();
            case "003_JA_12":
                return new CardInfo_003_JA_12();
            case "004_JA_12":
                return new CardInfo_004_JA_12();
            case "005_JA_12":
                return new CardInfo_005_JA_12();
            case "006_JA_12":
                return new CardInfo_006_JA_12();
            case "007_JA_12":
                return new CardInfo_007_JA_12();
            case "008_JA_12":
                return new CardInfo_008_JA_12();
            case "009_JA_12":
                return new CardInfo_009_JA_12();
            case "010_JA_12":
                return new CardInfo_010_JA_12();
            case "011_JA_12":
                return new CardInfo_011_JA_12();
            case "012_JA_12":
                return new CardInfo_012_JA_12();
            case "013_JA_12":
                return new CardInfo_013_JA_12();
            case "014_JA_12":
                return new CardInfo_014_JA_12();
            case "015_JA_12":
                return new CardInfo_015_JA_12();
            case "016_JA_12":
                return new CardInfo_016_JA_12();
            case "017_JA_12":
                return new CardInfo_017_JA_12();
            case "018_JA_12":
                return new CardInfo_018_JA_12();
            case "019_JA_12":
                return new CardInfo_019_JA_12();
            case "020_JA_12":
                return new CardInfo_020_JA_12();
            case "021_JA_12":
                return new CardInfo_021_JA_12();
            case "022_JA_12":
                return new CardInfo_022_JA_12();
            case "023_JA_12":
                return new CardInfo_023_JA_12();
            case "024_JA_12":
                return new CardInfo_024_JA_12();
            case "025_JA_12":
                return new CardInfo_025_JA_12();
            case "026_JA_12":
                return new CardInfo_026_JA_12();
            case "027_JA_12":
                return new CardInfo_027_JA_12();
            case "028_JA_12":
                return new CardInfo_028_JA_12();
            case "029_JA_12":
                return new CardInfo_029_JA_12();
            case "030_JA_12":
                return new CardInfo_030_JA_12();
            case "031_JA_12":
                return new CardInfo_031_JA_12();
            case "032_JA_12":
                return new CardInfo_032_JA_12();
            case "033_JA_12":
                return new CardInfo_033_JA_12();
            case "034_JA_12":
                return new CardInfo_034_JA_12();
            case "035_JA_12":
                return new CardInfo_035_JA_12();
            case "036_JA_12":
                return new CardInfo_036_JA_12();
            case "037_JA_12":
                return new CardInfo_037_JA_12();
            case "038_JA_12":
                return new CardInfo_038_JA_12();
            case "039_JA_12":
                return new CardInfo_039_JA_12();
            case "040_JA_12":
                return new CardInfo_040_JA_12();
            case "041_JA_12":
                return new CardInfo_041_JA_12();
            case "042_JA_12":
                return new CardInfo_042_JA_12();
            case "043_JA_12":
                return new CardInfo_043_JA_12();
            case "044_JA_12":
                return new CardInfo_044_JA_12();
            case "045_JA_12":
                return new CardInfo_045_JA_12();
            case "046_JA_12":
                return new CardInfo_046_JA_12();
            case "047_JA_12":
                return new CardInfo_047_JA_12();
            case "048_JA_12":
                return new CardInfo_048_JA_12();
            case "049_JA_12":
                return new CardInfo_049_JA_12();
            case "050_JA_12":
                return new CardInfo_050_JA_12();
            case "051_JA_12":
                return new CardInfo_051_JA_12();
            case "052_JA_12":
                return new CardInfo_052_JA_12();
            case "053_JA_12":
                return new CardInfo_053_JA_12();
            case "054_JA_12":
                return new CardInfo_054_JA_12();
            case "055_JA_12":
                return new CardInfo_055_JA_12();
            case "056_JA_12":
                return new CardInfo_056_JA_12();
            case "057_JA_12":
                return new CardInfo_057_JA_12();
            case "058_JA_12":
                return new CardInfo_058_JA_12();
            case "059_JA_12":
                return new CardInfo_059_JA_12();
            case "060_JA_12":
                return new CardInfo_060_JA_12();
            case "061_JA_12":
                return new CardInfo_061_JA_12();
            case "062_JA_12":
                return new CardInfo_062_JA_12();
            case "063_JA_12":
                return new CardInfo_063_JA_12();
            case "064_JA_12":
                return new CardInfo_064_JA_12();
            case "065_JA_12":
                return new CardInfo_065_JA_12();
            case "066_JA_12":
                return new CardInfo_066_JA_12();
            case "067_JA_12":
                return new CardInfo_067_JA_12();
            case "068_JA_12":
                return new CardInfo_068_JA_12();
            case "069_JA_12":
                return new CardInfo_069_JA_12();
            case "070_JA_12":
                return new CardInfo_070_JA_12();
            case "071_JA_12":
                return new CardInfo_071_JA_12();
            case "072_JA_12":
                return new CardInfo_072_JA_12();
            case "073_JA_12":
                return new CardInfo_073_JA_12();
            case "074_JA_12":
                return new CardInfo_074_JA_12();
            case "075_JA_12":
                return new CardInfo_075_JA_12();
            case "076_JA_12":
                return new CardInfo_076_JA_12();
            case "077_JA_12":
                return new CardInfo_077_JA_12();
            case "078_JA_12":
                return new CardInfo_078_JA_12();
            case "079_JA_12":
                return new CardInfo_079_JA_12();
            case "080_JA_12":
                return new CardInfo_080_JA_12();
            case "081_JA_12":
                return new CardInfo_081_JA_12();
            case "082_JA_12":
                return new CardInfo_082_JA_12();
            case "083_JA_12":
                return new CardInfo_083_JA_12();
            case "084_JA_12":
                return new CardInfo_084_JA_12();
            case "085_JA_12":
                return new CardInfo_085_JA_12();
            case "086_JA_12":
                return new CardInfo_086_JA_12();
            case "087_JA_12":
                return new CardInfo_087_JA_12();
            case "088_JA_12":
                return new CardInfo_088_JA_12();
            case "089_JA_12":
                return new CardInfo_089_JA_12();
            case "090_JA_12":
                return new CardInfo_090_JA_12();
            case "091_JA_12":
                return new CardInfo_091_JA_12();
            case "092_JA_12":
                return new CardInfo_092_JA_12();
            case "093_JA_12":
                return new CardInfo_093_JA_12();
            case "094_JA_12":
                return new CardInfo_094_JA_12();
            case "095_JA_12":
                return new CardInfo_095_JA_12();
            case "096_JA_12":
                return new CardInfo_096_JA_12();
            case "097_JA_12":
                return new CardInfo_097_JA_12();
            case "098_JA_12":
                return new CardInfo_098_JA_12();
            case "099_JA_12":
                return new CardInfo_099_JA_12();
            case "100_JA_12":
                return new CardInfo_100_JA_12();
            case "101_JA_12":
                return new CardInfo_101_JA_12();
            case "102_JA_12":
                return new CardInfo_102_JA_12();
            case "103_JA_12":
                return new CardInfo_103_JA_12();
            case "104_JA_12":
                return new CardInfo_104_JA_12();
            case "105_JA_12":
                return new CardInfo_105_JA_12();
            case "106_JA_12":
                return new CardInfo_106_JA_12();
            case "107_JA_12":
                return new CardInfo_107_JA_12();
            case "108_JA_12":
                return new CardInfo_108_JA_12();
            case "109_JA_12":
                return new CardInfo_109_JA_12();
            case "110_JA_12":
                return new CardInfo_110_JA_12();
            case "111_JA_12":
                return new CardInfo_111_JA_12();
            case "112_JA_12":
                return new CardInfo_112_JA_12();
            case "113_JA_12":
                return new CardInfo_113_JA_12();
            case "114_JA_12":
                return new CardInfo_114_JA_12();
            case "115_JA_12":
                return new CardInfo_115_JA_12();
            case "116_JA_12":
                return new CardInfo_116_JA_12();
            case "117_JA_12":
                return new CardInfo_117_JA_12();
            case "118_JA_12":
                return new CardInfo_118_JA_12();
            case "119_JA_12":
                return new CardInfo_119_JA_12();
            case "120_JA_12":
                return new CardInfo_120_JA_12();
            case "121_JA_12":
                return new CardInfo_121_JA_12();
            case "122_JA_12":
                return new CardInfo_122_JA_12();
            case "123_JA_12":
                return new CardInfo_123_JA_12();
            case "124_JA_12":
                return new CardInfo_124_JA_12();
            case "125_JA_12":
                return new CardInfo_125_JA_12();
            case "126_JA_12":
                return new CardInfo_126_JA_12();
            case "127_JA_12":
                return new CardInfo_127_JA_12();
            case "128_JA_12":
                return new CardInfo_128_JA_12();
            case "129_JA_12":
                return new CardInfo_129_JA_12();
            case "130_JA_12":
                return new CardInfo_130_JA_12();
            case "131_JA_12":
                return new CardInfo_131_JA_12();
            case "132_JA_12":
                return new CardInfo_132_JA_12();
            case "133_JA_12":
                return new CardInfo_133_JA_12();
            case "134_JA_12":
                return new CardInfo_134_JA_12();
            case "135_JA_12":
                return new CardInfo_135_JA_12();
            case "136_JA_12":
                return new CardInfo_136_JA_12();
            case "137_JA_12":
                return new CardInfo_137_JA_12();
            case "138_JA_12":
                return new CardInfo_138_JA_12();
            case "139_JA_12":
                return new CardInfo_139_JA_12();
            case "140_JA_12":
                return new CardInfo_140_JA_12();
            case "141_JA_12":
                return new CardInfo_141_JA_12();
            case "142_JA_12":
                return new CardInfo_142_JA_12();
            case "143_JA_12":
                return new CardInfo_143_JA_12();
            case "144_JA_12":
                return new CardInfo_144_JA_12();
            case "145_JA_12":
                return new CardInfo_145_JA_12();
            case "146_JA_12":
                return new CardInfo_146_JA_12();
            case "147_JA_12":
                return new CardInfo_147_JA_12();
            case "148_JA_12":
                return new CardInfo_148_JA_12();
            case "149_JA_12":
                return new CardInfo_149_JA_12();
            case "150_JA_12":
                return new CardInfo_150_JA_12();
            case "151_JA_12":
                return new CardInfo_151_JA_12();
            case "152_JA_12":
                return new CardInfo_152_JA_12();
            case "153_JA_12":
                return new CardInfo_153_JA_12();
            case "154_JA_12":
                return new CardInfo_154_JA_12();
            case "155_JA_12":
                return new CardInfo_155_JA_12();
            case "156_JA_12":
                return new CardInfo_156_JA_12();
            case "157_JA_12":
                return new CardInfo_157_JA_12();
            case "158_JA_12":
                return new CardInfo_158_JA_12();
            case "159_JA_12":
                return new CardInfo_159_JA_12();
            case "160_JA_12":
                return new CardInfo_160_JA_12();
            case "161_JA_12":
                return new CardInfo_161_JA_12();
            case "162_JA_12":
                return new CardInfo_162_JA_12();
            case "163_JA_12":
                return new CardInfo_163_JA_12();
            case "164_JA_12":
                return new CardInfo_164_JA_12();
            case "165_JA_12":
                return new CardInfo_165_JA_12();
            case "166_JA_12":
                return new CardInfo_166_JA_12();
            case "167_JA_12":
                return new CardInfo_167_JA_12();
            case "168_JA_12":
                return new CardInfo_168_JA_12();
            case "169_JA_12":
                return new CardInfo_169_JA_12();
            case "170_JA_12":
                return new CardInfo_170_JA_12();
            case "171_JA_12":
                return new CardInfo_171_JA_12();
            case "172_JA_12":
                return new CardInfo_172_JA_12();
            case "173_JA_12":
                return new CardInfo_173_JA_12();
            case "174_JA_12":
                return new CardInfo_174_JA_12();
            case "175_JA_12":
                return new CardInfo_175_JA_12();
            case "176_JA_12":
                return new CardInfo_176_JA_12();
            case "177_JA_12":
                return new CardInfo_177_JA_12();
            case "178_JA_12":
                return new CardInfo_178_JA_12();
            case "179_JA_12":
                return new CardInfo_179_JA_12();
            case "180_JA_12":
                return new CardInfo_180_JA_12();
            case "181_JA_12":
                return new CardInfo_181_JA_12();
            case "182_JA_12":
                return new CardInfo_182_JA_12();
            case "183_JA_12":
                return new CardInfo_183_JA_12();
            case "184_JA_12":
                return new CardInfo_184_JA_12();
            case "185_JA_12":
                return new CardInfo_185_JA_12();
            case "186_JA_12":
                return new CardInfo_186_JA_12();
            case "187_JA_12":
                return new CardInfo_187_JA_12();
            case "188_JA_12":
                return new CardInfo_188_JA_12();
            case "189_JA_12":
                return new CardInfo_189_JA_12();
            case "190_JA_12":
                return new CardInfo_190_JA_12();
            case "191_JA_12":
                return new CardInfo_191_JA_12();
            case "192_JA_12":
                return new CardInfo_192_JA_12();
            case "193_JA_12":
                return new CardInfo_193_JA_12();
            case "194_JA_12":
                return new CardInfo_194_JA_12();
            case "195_JA_12":
                return new CardInfo_195_JA_12();
            case "196_JA_12":
                return new CardInfo_196_JA_12();
            case "197_JA_12":
                return new CardInfo_197_JA_12();
            case "198_JA_12":
                return new CardInfo_198_JA_12();
            case "199_JA_12":
                return new CardInfo_199_JA_12();
            case "200_JA_12":
                return new CardInfo_200_JA_12();
            case "201_JA_12":
                return new CardInfo_201_JA_12();
            case "202_JA_12":
                return new CardInfo_202_JA_12();
            case "203_JA_12":
                return new CardInfo_203_JA_12();
            case "204_JA_12":
                return new CardInfo_204_JA_12();
            case "205_JA_12":
                return new CardInfo_205_JA_12();
            case "206_JA_12":
                return new CardInfo_206_JA_12();
            case "207_JA_12":
                return new CardInfo_207_JA_12();
            case "208_JA_12":
                return new CardInfo_208_JA_12();
            case "209_JA_12":
                return new CardInfo_209_JA_12();
            case "210_JA_12":
                return new CardInfo_210_JA_12();
            case "211_JA_12":
                return new CardInfo_211_JA_12();
            case "212_JA_12":
                return new CardInfo_212_JA_12();
            case "213_JA_12":
                return new CardInfo_213_JA_12();
            case "214_JA_12":
                return new CardInfo_214_JA_12();
            case "215_JA_12":
                return new CardInfo_215_JA_12();
            case "216_JA_12":
                return new CardInfo_216_JA_12();
            case "217_JA_12":
                return new CardInfo_217_JA_12();
            case "218_JA_12":
                return new CardInfo_218_JA_12();
            case "219_JA_12":
                return new CardInfo_219_JA_12();
            case "220_JA_12":
                return new CardInfo_220_JA_12();
            case "221_JA_12":
                return new CardInfo_221_JA_12();
            case "222_JA_12":
                return new CardInfo_222_JA_12();
            case "223_JA_12":
                return new CardInfo_223_JA_12();
            case "224_JA_12":
                return new CardInfo_224_JA_12();
            case "225_JA_12":
                return new CardInfo_225_JA_12();
            case "226_JA_12":
                return new CardInfo_226_JA_12();
            case "227_JA_12":
                return new CardInfo_227_JA_12();
            case "228_JA_12":
                return new CardInfo_228_JA_12();
            case "229_JA_12":
                return new CardInfo_229_JA_12();
            case "230_JA_12":
                return new CardInfo_230_JA_12();
            case "231_JA_12":
                return new CardInfo_231_JA_12();
            case "232_JA_12":
                return new CardInfo_232_JA_12();
            case "233_JA_12":
                return new CardInfo_233_JA_12();
            case "234_JA_12":
                return new CardInfo_234_JA_12();
            case "235_JA_12":
                return new CardInfo_235_JA_12();
            case "236_JA_12":
                return new CardInfo_236_JA_12();
            case "237_JA_12":
                return new CardInfo_237_JA_12();
            case "238_JA_12":
                return new CardInfo_238_JA_12();
            case "239_JA_12":
                return new CardInfo_239_JA_12();
            case "240_JA_12":
                return new CardInfo_240_JA_12();
            case "241_JA_12":
                return new CardInfo_241_JA_12();
            case "242_JA_12":
                return new CardInfo_242_JA_12();
        }
        switch (paramater)
        {
            case "001_JA_13":
                return new CardInfo_001_JA_13();
            case "002_JA_13":
                return new CardInfo_002_JA_13();
            case "003_JA_13":
                return new CardInfo_003_JA_13();
            case "004_JA_13":
                return new CardInfo_004_JA_13();
            case "005_JA_13":
                return new CardInfo_005_JA_13();
            case "006_JA_13":
                return new CardInfo_006_JA_13();
            case "007_JA_13":
                return new CardInfo_007_JA_13();
            case "008_JA_13":
                return new CardInfo_008_JA_13();
            case "009_JA_13":
                return new CardInfo_009_JA_13();
            case "010_JA_13":
                return new CardInfo_010_JA_13();
            case "011_JA_13":
                return new CardInfo_011_JA_13();
            case "012_JA_13":
                return new CardInfo_012_JA_13();
            case "013_JA_13":
                return new CardInfo_013_JA_13();
            case "014_JA_13":
                return new CardInfo_014_JA_13();
            case "015_JA_13":
                return new CardInfo_015_JA_13();
            case "016_JA_13":
                return new CardInfo_016_JA_13();
            case "017_JA_13":
                return new CardInfo_017_JA_13();
            case "018_JA_13":
                return new CardInfo_018_JA_13();
            case "019_JA_13":
                return new CardInfo_019_JA_13();
            case "020_JA_13":
                return new CardInfo_020_JA_13();
            case "021_JA_13":
                return new CardInfo_021_JA_13();
            case "022_JA_13":
                return new CardInfo_022_JA_13();
            case "023_JA_13":
                return new CardInfo_023_JA_13();
            case "024_JA_13":
                return new CardInfo_024_JA_13();
            case "025_JA_13":
                return new CardInfo_025_JA_13();
            case "026_JA_13":
                return new CardInfo_026_JA_13();
            case "027_JA_13":
                return new CardInfo_027_JA_13();
            case "028_JA_13":
                return new CardInfo_028_JA_13();
            case "029_JA_13":
                return new CardInfo_029_JA_13();
            case "030_JA_13":
                return new CardInfo_030_JA_13();
            case "031_JA_13":
                return new CardInfo_031_JA_13();
            case "032_JA_13":
                return new CardInfo_032_JA_13();
            case "033_JA_13":
                return new CardInfo_033_JA_13();
            case "034_JA_13":
                return new CardInfo_034_JA_13();
            case "035_JA_13":
                return new CardInfo_035_JA_13();
            case "036_JA_13":
                return new CardInfo_036_JA_13();
            case "037_JA_13":
                return new CardInfo_037_JA_13();
            case "038_JA_13":
                return new CardInfo_038_JA_13();
            case "039_JA_13":
                return new CardInfo_039_JA_13();
            case "040_JA_13":
                return new CardInfo_040_JA_13();
            case "041_JA_13":
                return new CardInfo_041_JA_13();
            case "042_JA_13":
                return new CardInfo_042_JA_13();
            case "043_JA_13":
                return new CardInfo_043_JA_13();
            case "044_JA_13":
                return new CardInfo_044_JA_13();
            case "045_JA_13":
                return new CardInfo_045_JA_13();
            case "046_JA_13":
                return new CardInfo_046_JA_13();
            case "047_JA_13":
                return new CardInfo_047_JA_13();
            case "048_JA_13":
                return new CardInfo_048_JA_13();
            case "049_JA_13":
                return new CardInfo_049_JA_13();
            case "050_JA_13":
                return new CardInfo_050_JA_13();
            case "051_JA_13":
                return new CardInfo_051_JA_13();
            case "052_JA_13":
                return new CardInfo_052_JA_13();
            case "053_JA_13":
                return new CardInfo_053_JA_13();
            case "054_JA_13":
                return new CardInfo_054_JA_13();
            case "055_JA_13":
                return new CardInfo_055_JA_13();
            case "056_JA_13":
                return new CardInfo_056_JA_13();
            case "057_JA_13":
                return new CardInfo_057_JA_13();
            case "058_JA_13":
                return new CardInfo_058_JA_13();
            case "059_JA_13":
                return new CardInfo_059_JA_13();
            case "060_JA_13":
                return new CardInfo_060_JA_13();
            case "061_JA_13":
                return new CardInfo_061_JA_13();
            case "062_JA_13":
                return new CardInfo_062_JA_13();
            case "063_JA_13":
                return new CardInfo_063_JA_13();
            case "064_JA_13":
                return new CardInfo_064_JA_13();
            case "065_JA_13":
                return new CardInfo_065_JA_13();
            case "066_JA_13":
                return new CardInfo_066_JA_13();
            case "067_JA_13":
                return new CardInfo_067_JA_13();
            case "068_JA_13":
                return new CardInfo_068_JA_13();
            case "069_JA_13":
                return new CardInfo_069_JA_13();
            case "070_JA_13":
                return new CardInfo_070_JA_13();
            case "071_JA_13":
                return new CardInfo_071_JA_13();
            case "072_JA_13":
                return new CardInfo_072_JA_13();
            case "073_JA_13":
                return new CardInfo_073_JA_13();
            case "074_JA_13":
                return new CardInfo_074_JA_13();
            case "075_JA_13":
                return new CardInfo_075_JA_13();
            case "076_JA_13":
                return new CardInfo_076_JA_13();
            case "077_JA_13":
                return new CardInfo_077_JA_13();
            case "078_JA_13":
                return new CardInfo_078_JA_13();
            case "079_JA_13":
                return new CardInfo_079_JA_13();
            case "080_JA_13":
                return new CardInfo_080_JA_13();
            case "081_JA_13":
                return new CardInfo_081_JA_13();
            case "082_JA_13":
                return new CardInfo_082_JA_13();
            case "083_JA_13":
                return new CardInfo_083_JA_13();
            case "084_JA_13":
                return new CardInfo_084_JA_13();
            case "085_JA_13":
                return new CardInfo_085_JA_13();
            case "086_JA_13":
                return new CardInfo_086_JA_13();
            case "087_JA_13":
                return new CardInfo_087_JA_13();
            case "088_JA_13":
                return new CardInfo_088_JA_13();
            case "089_JA_13":
                return new CardInfo_089_JA_13();
            case "090_JA_13":
                return new CardInfo_090_JA_13();
            case "091_JA_13":
                return new CardInfo_091_JA_13();
            case "092_JA_13":
                return new CardInfo_092_JA_13();
            case "093_JA_13":
                return new CardInfo_093_JA_13();
            case "094_JA_13":
                return new CardInfo_094_JA_13();
            case "095_JA_13":
                return new CardInfo_095_JA_13();
            case "096_JA_13":
                return new CardInfo_096_JA_13();
            case "097_JA_13":
                return new CardInfo_097_JA_13();
            case "098_JA_13":
                return new CardInfo_098_JA_13();
            case "099_JA_13":
                return new CardInfo_099_JA_13();
            case "100_JA_13":
                return new CardInfo_100_JA_13();
            case "101_JA_13":
                return new CardInfo_101_JA_13();
            case "102_JA_13":
                return new CardInfo_102_JA_13();
            case "103_JA_13":
                return new CardInfo_103_JA_13();
            case "104_JA_13":
                return new CardInfo_104_JA_13();
            case "105_JA_13":
                return new CardInfo_105_JA_13();
            case "106_JA_13":
                return new CardInfo_106_JA_13();
            case "107_JA_13":
                return new CardInfo_107_JA_13();
            case "108_JA_13":
                return new CardInfo_108_JA_13();
            case "109_JA_13":
                return new CardInfo_109_JA_13();
            case "110_JA_13":
                return new CardInfo_110_JA_13();
            case "111_JA_13":
                return new CardInfo_111_JA_13();
            case "112_JA_13":
                return new CardInfo_112_JA_13();
            case "113_JA_13":
                return new CardInfo_113_JA_13();
            case "114_JA_13":
                return new CardInfo_114_JA_13();
            case "115_JA_13":
                return new CardInfo_115_JA_13();
            case "116_JA_13":
                return new CardInfo_116_JA_13();
            case "117_JA_13":
                return new CardInfo_117_JA_13();
            case "118_JA_13":
                return new CardInfo_118_JA_13();
            case "119_JA_13":
                return new CardInfo_119_JA_13();
            case "120_JA_13":
                return new CardInfo_120_JA_13();
            case "121_JA_13":
                return new CardInfo_121_JA_13();
            case "122_JA_13":
                return new CardInfo_122_JA_13();
            case "123_JA_13":
                return new CardInfo_123_JA_13();
            case "124_JA_13":
                return new CardInfo_124_JA_13();
            case "125_JA_13":
                return new CardInfo_125_JA_13();
            case "126_JA_13":
                return new CardInfo_126_JA_13();
            case "127_JA_13":
                return new CardInfo_127_JA_13();
            case "128_JA_13":
                return new CardInfo_128_JA_13();
            case "129_JA_13":
                return new CardInfo_129_JA_13();
            case "130_JA_13":
                return new CardInfo_130_JA_13();
            case "131_JA_13":
                return new CardInfo_131_JA_13();
            case "132_JA_13":
                return new CardInfo_132_JA_13();
            case "133_JA_13":
                return new CardInfo_133_JA_13();
            case "134_JA_13":
                return new CardInfo_134_JA_13();
            case "135_JA_13":
                return new CardInfo_135_JA_13();
            case "136_JA_13":
                return new CardInfo_136_JA_13();
            case "137_JA_13":
                return new CardInfo_137_JA_13();
            case "138_JA_13":
                return new CardInfo_138_JA_13();
            case "139_JA_13":
                return new CardInfo_139_JA_13();
            case "140_JA_13":
                return new CardInfo_140_JA_13();
            case "141_JA_13":
                return new CardInfo_141_JA_13();
            case "142_JA_13":
                return new CardInfo_142_JA_13();
            case "143_JA_13":
                return new CardInfo_143_JA_13();
            case "144_JA_13":
                return new CardInfo_144_JA_13();
            case "145_JA_13":
                return new CardInfo_145_JA_13();
            case "146_JA_13":
                return new CardInfo_146_JA_13();
            case "147_JA_13":
                return new CardInfo_147_JA_13();
            case "148_JA_13":
                return new CardInfo_148_JA_13();
            case "149_JA_13":
                return new CardInfo_149_JA_13();
            case "150_JA_13":
                return new CardInfo_150_JA_13();
            case "151_JA_13":
                return new CardInfo_151_JA_13();
            case "152_JA_13":
                return new CardInfo_152_JA_13();
            case "153_JA_13":
                return new CardInfo_153_JA_13();
            case "154_JA_13":
                return new CardInfo_154_JA_13();
            case "155_JA_13":
                return new CardInfo_155_JA_13();
            case "156_JA_13":
                return new CardInfo_156_JA_13();
            case "157_JA_13":
                return new CardInfo_157_JA_13();
            case "158_JA_13":
                return new CardInfo_158_JA_13();
            case "159_JA_13":
                return new CardInfo_159_JA_13();
            case "160_JA_13":
                return new CardInfo_160_JA_13();
            case "161_JA_13":
                return new CardInfo_161_JA_13();
            case "162_JA_13":
                return new CardInfo_162_JA_13();
            case "163_JA_13":
                return new CardInfo_163_JA_13();
            case "164_JA_13":
                return new CardInfo_164_JA_13();
            case "165_JA_13":
                return new CardInfo_165_JA_13();
            case "166_JA_13":
                return new CardInfo_166_JA_13();
            case "167_JA_13":
                return new CardInfo_167_JA_13();
            case "168_JA_13":
                return new CardInfo_168_JA_13();
            case "169_JA_13":
                return new CardInfo_169_JA_13();
            case "170_JA_13":
                return new CardInfo_170_JA_13();
            case "171_JA_13":
                return new CardInfo_171_JA_13();
            case "172_JA_13":
                return new CardInfo_172_JA_13();
            case "173_JA_13":
                return new CardInfo_173_JA_13();
            case "174_JA_13":
                return new CardInfo_174_JA_13();
            case "175_JA_13":
                return new CardInfo_175_JA_13();
            case "176_JA_13":
                return new CardInfo_176_JA_13();
            case "177_JA_13":
                return new CardInfo_177_JA_13();
            case "178_JA_13":
                return new CardInfo_178_JA_13();
            case "179_JA_13":
                return new CardInfo_179_JA_13();
            case "180_JA_13":
                return new CardInfo_180_JA_13();
            case "181_JA_13":
                return new CardInfo_181_JA_13();
            case "182_JA_13":
                return new CardInfo_182_JA_13();
            case "183_JA_13":
                return new CardInfo_183_JA_13();
            case "184_JA_13":
                return new CardInfo_184_JA_13();
            case "185_JA_13":
                return new CardInfo_185_JA_13();
            case "186_JA_13":
                return new CardInfo_186_JA_13();
            case "187_JA_13":
                return new CardInfo_187_JA_13();
            case "188_JA_13":
                return new CardInfo_188_JA_13();
            case "189_JA_13":
                return new CardInfo_189_JA_13();
            case "190_JA_13":
                return new CardInfo_190_JA_13();
            case "191_JA_13":
                return new CardInfo_191_JA_13();
            case "192_JA_13":
                return new CardInfo_192_JA_13();
            case "193_JA_13":
                return new CardInfo_193_JA_13();
            case "194_JA_13":
                return new CardInfo_194_JA_13();
            case "195_JA_13":
                return new CardInfo_195_JA_13();
            case "196_JA_13":
                return new CardInfo_196_JA_13();
            case "197_JA_13":
                return new CardInfo_197_JA_13();
            case "198_JA_13":
                return new CardInfo_198_JA_13();
            case "199_JA_13":
                return new CardInfo_199_JA_13();
            case "200_JA_13":
                return new CardInfo_200_JA_13();
            case "201_JA_13":
                return new CardInfo_201_JA_13();
            case "202_JA_13":
                return new CardInfo_202_JA_13();
            case "203_JA_13":
                return new CardInfo_203_JA_13();
            case "204_JA_13":
                return new CardInfo_204_JA_13();
            case "205_JA_13":
                return new CardInfo_205_JA_13();
            case "206_JA_13":
                return new CardInfo_206_JA_13();
            case "207_JA_13":
                return new CardInfo_207_JA_13();
            case "208_JA_13":
                return new CardInfo_208_JA_13();
            case "209_JA_13":
                return new CardInfo_209_JA_13();
            case "210_JA_13":
                return new CardInfo_210_JA_13();
            case "211_JA_13":
                return new CardInfo_211_JA_13();
            case "212_JA_13":
                return new CardInfo_212_JA_13();
            case "213_JA_13":
                return new CardInfo_213_JA_13();
            case "214_JA_13":
                return new CardInfo_214_JA_13();
            case "215_JA_13":
                return new CardInfo_215_JA_13();
            case "216_JA_13":
                return new CardInfo_216_JA_13();
            case "217_JA_13":
                return new CardInfo_217_JA_13();
            case "218_JA_13":
                return new CardInfo_218_JA_13();
            case "219_JA_13":
                return new CardInfo_219_JA_13();
            case "220_JA_13":
                return new CardInfo_220_JA_13();
            case "221_JA_13":
                return new CardInfo_221_JA_13();
            case "222_JA_13":
                return new CardInfo_222_JA_13();
            case "223_JA_13":
                return new CardInfo_223_JA_13();
            case "224_JA_13":
                return new CardInfo_224_JA_13();
            case "225_JA_13":
                return new CardInfo_225_JA_13();
            case "226_JA_13":
                return new CardInfo_226_JA_13();
            case "227_JA_13":
                return new CardInfo_227_JA_13();
            case "228_JA_13":
                return new CardInfo_228_JA_13();
            case "229_JA_13":
                return new CardInfo_229_JA_13();
            case "230_JA_13":
                return new CardInfo_230_JA_13();
            case "231_JA_13":
                return new CardInfo_231_JA_13();
            case "232_JA_13":
                return new CardInfo_232_JA_13();
            case "233_JA_13":
                return new CardInfo_233_JA_13();
            case "234_JA_13":
                return new CardInfo_234_JA_13();
            case "235_JA_13":
                return new CardInfo_235_JA_13();
            case "236_JA_13":
                return new CardInfo_236_JA_13();
            case "237_JA_13":
                return new CardInfo_237_JA_13();
            case "238_JA_13":
                return new CardInfo_238_JA_13();
            case "239_JA_13":
                return new CardInfo_239_JA_13();
            case "240_JA_13":
                return new CardInfo_240_JA_13();
            case "241_JA_13":
                return new CardInfo_241_JA_13();
            case "242_JA_13":
                return new CardInfo_242_JA_13();
            case "243_JA_13":
                return new CardInfo_243_JA_13();
            case "244_JA_13":
                return new CardInfo_244_JA_13();
            case "245_JA_13":
                return new CardInfo_245_JA_13();
        }
        switch (paramater)
        {
            case "001_JA_14":
                return new CardInfo_001_JA_14();
            case "002_JA_14":
                return new CardInfo_002_JA_14();
            case "003_JA_14":
                return new CardInfo_003_JA_14();
            case "004_JA_14":
                return new CardInfo_004_JA_14();
            case "005_JA_14":
                return new CardInfo_005_JA_14();
            case "006_JA_14":
                return new CardInfo_006_JA_14();
            case "007_JA_14":
                return new CardInfo_007_JA_14();
            case "008_JA_14":
                return new CardInfo_008_JA_14();
            case "009_JA_14":
                return new CardInfo_009_JA_14();
            case "010_JA_14":
                return new CardInfo_010_JA_14();
            case "011_JA_14":
                return new CardInfo_011_JA_14();
            case "012_JA_14":
                return new CardInfo_012_JA_14();
            case "013_JA_14":
                return new CardInfo_013_JA_14();
            case "014_JA_14":
                return new CardInfo_014_JA_14();
            case "015_JA_14":
                return new CardInfo_015_JA_14();
            case "016_JA_14":
                return new CardInfo_016_JA_14();
            case "017_JA_14":
                return new CardInfo_017_JA_14();
            case "018_JA_14":
                return new CardInfo_018_JA_14();
            case "019_JA_14":
                return new CardInfo_019_JA_14();
            case "020_JA_14":
                return new CardInfo_020_JA_14();
            case "021_JA_14":
                return new CardInfo_021_JA_14();
            case "022_JA_14":
                return new CardInfo_022_JA_14();
            case "023_JA_14":
                return new CardInfo_023_JA_14();
            case "024_JA_14":
                return new CardInfo_024_JA_14();
            case "025_JA_14":
                return new CardInfo_025_JA_14();
            case "026_JA_14":
                return new CardInfo_026_JA_14();
            case "027_JA_14":
                return new CardInfo_027_JA_14();
            case "028_JA_14":
                return new CardInfo_028_JA_14();
            case "029_JA_14":
                return new CardInfo_029_JA_14();
            case "030_JA_14":
                return new CardInfo_030_JA_14();
            case "031_JA_14":
                return new CardInfo_031_JA_14();
            case "032_JA_14":
                return new CardInfo_032_JA_14();
            case "033_JA_14":
                return new CardInfo_033_JA_14();
            case "034_JA_14":
                return new CardInfo_034_JA_14();
            case "035_JA_14":
                return new CardInfo_035_JA_14();
            case "036_JA_14":
                return new CardInfo_036_JA_14();
            case "037_JA_14":
                return new CardInfo_037_JA_14();
            case "038_JA_14":
                return new CardInfo_038_JA_14();
            case "039_JA_14":
                return new CardInfo_039_JA_14();
            case "040_JA_14":
                return new CardInfo_040_JA_14();
            case "041_JA_14":
                return new CardInfo_041_JA_14();
            case "042_JA_14":
                return new CardInfo_042_JA_14();
            case "043_JA_14":
                return new CardInfo_043_JA_14();
            case "044_JA_14":
                return new CardInfo_044_JA_14();
            case "045_JA_14":
                return new CardInfo_045_JA_14();
            case "046_JA_14":
                return new CardInfo_046_JA_14();
            case "047_JA_14":
                return new CardInfo_047_JA_14();
            case "048_JA_14":
                return new CardInfo_048_JA_14();
            case "049_JA_14":
                return new CardInfo_049_JA_14();
            case "050_JA_14":
                return new CardInfo_050_JA_14();
            case "051_JA_14":
                return new CardInfo_051_JA_14();
            case "052_JA_14":
                return new CardInfo_052_JA_14();
            case "053_JA_14":
                return new CardInfo_053_JA_14();
            case "054_JA_14":
                return new CardInfo_054_JA_14();
            case "055_JA_14":
                return new CardInfo_055_JA_14();
            case "056_JA_14":
                return new CardInfo_056_JA_14();
            case "057_JA_14":
                return new CardInfo_057_JA_14();
            case "058_JA_14":
                return new CardInfo_058_JA_14();
            case "059_JA_14":
                return new CardInfo_059_JA_14();
            case "060_JA_14":
                return new CardInfo_060_JA_14();
            case "061_JA_14":
                return new CardInfo_061_JA_14();
            case "062_JA_14":
                return new CardInfo_062_JA_14();
            case "063_JA_14":
                return new CardInfo_063_JA_14();
            case "064_JA_14":
                return new CardInfo_064_JA_14();
            case "065_JA_14":
                return new CardInfo_065_JA_14();
            case "066_JA_14":
                return new CardInfo_066_JA_14();
            case "067_JA_14":
                return new CardInfo_067_JA_14();
            case "068_JA_14":
                return new CardInfo_068_JA_14();
            case "069_JA_14":
                return new CardInfo_069_JA_14();
            case "070_JA_14":
                return new CardInfo_070_JA_14();
            case "071_JA_14":
                return new CardInfo_071_JA_14();
            case "072_JA_14":
                return new CardInfo_072_JA_14();
            case "073_JA_14":
                return new CardInfo_073_JA_14();
            case "074_JA_14":
                return new CardInfo_074_JA_14();
            case "075_JA_14":
                return new CardInfo_075_JA_14();
            case "076_JA_14":
                return new CardInfo_076_JA_14();
            case "077_JA_14":
                return new CardInfo_077_JA_14();
            case "078_JA_14":
                return new CardInfo_078_JA_14();
            case "079_JA_14":
                return new CardInfo_079_JA_14();
            case "080_JA_14":
                return new CardInfo_080_JA_14();
            case "081_JA_14":
                return new CardInfo_081_JA_14();
            case "082_JA_14":
                return new CardInfo_082_JA_14();
            case "083_JA_14":
                return new CardInfo_083_JA_14();
            case "084_JA_14":
                return new CardInfo_084_JA_14();
            case "085_JA_14":
                return new CardInfo_085_JA_14();
            case "086_JA_14":
                return new CardInfo_086_JA_14();
            case "087_JA_14":
                return new CardInfo_087_JA_14();
            case "088_JA_14":
                return new CardInfo_088_JA_14();
            case "089_JA_14":
                return new CardInfo_089_JA_14();
            case "090_JA_14":
                return new CardInfo_090_JA_14();
            case "091_JA_14":
                return new CardInfo_091_JA_14();
            case "092_JA_14":
                return new CardInfo_092_JA_14();
            case "093_JA_14":
                return new CardInfo_093_JA_14();
            case "094_JA_14":
                return new CardInfo_094_JA_14();
            case "095_JA_14":
                return new CardInfo_095_JA_14();
            case "096_JA_14":
                return new CardInfo_096_JA_14();
            case "097_JA_14":
                return new CardInfo_097_JA_14();
            case "098_JA_14":
                return new CardInfo_098_JA_14();
            case "099_JA_14":
                return new CardInfo_099_JA_14();
            case "100_JA_14":
                return new CardInfo_100_JA_14();
            case "101_JA_14":
                return new CardInfo_101_JA_14();
            case "102_JA_14":
                return new CardInfo_102_JA_14();
            case "103_JA_14":
                return new CardInfo_103_JA_14();
            case "104_JA_14":
                return new CardInfo_104_JA_14();
            case "105_JA_14":
                return new CardInfo_105_JA_14();
            case "106_JA_14":
                return new CardInfo_106_JA_14();
            case "107_JA_14":
                return new CardInfo_107_JA_14();
            case "108_JA_14":
                return new CardInfo_108_JA_14();
            case "109_JA_14":
                return new CardInfo_109_JA_14();
            case "110_JA_14":
                return new CardInfo_110_JA_14();
            case "111_JA_14":
                return new CardInfo_111_JA_14();
            case "112_JA_14":
                return new CardInfo_112_JA_14();
            case "113_JA_14":
                return new CardInfo_113_JA_14();
            case "114_JA_14":
                return new CardInfo_114_JA_14();
            case "115_JA_14":
                return new CardInfo_115_JA_14();
            case "116_JA_14":
                return new CardInfo_116_JA_14();
            case "117_JA_14":
                return new CardInfo_117_JA_14();
            case "118_JA_14":
                return new CardInfo_118_JA_14();
            case "119_JA_14":
                return new CardInfo_119_JA_14();
            case "120_JA_14":
                return new CardInfo_120_JA_14();
            case "121_JA_14":
                return new CardInfo_121_JA_14();
            case "122_JA_14":
                return new CardInfo_122_JA_14();
            case "123_JA_14":
                return new CardInfo_123_JA_14();
            case "124_JA_14":
                return new CardInfo_124_JA_14();
            case "125_JA_14":
                return new CardInfo_125_JA_14();
            case "126_JA_14":
                return new CardInfo_126_JA_14();
            case "127_JA_14":
                return new CardInfo_127_JA_14();
            case "128_JA_14":
                return new CardInfo_128_JA_14();
            case "129_JA_14":
                return new CardInfo_129_JA_14();
            case "130_JA_14":
                return new CardInfo_130_JA_14();
            case "131_JA_14":
                return new CardInfo_131_JA_14();
            case "132_JA_14":
                return new CardInfo_132_JA_14();
            case "133_JA_14":
                return new CardInfo_133_JA_14();
            case "134_JA_14":
                return new CardInfo_134_JA_14();
            case "135_JA_14":
                return new CardInfo_135_JA_14();
            case "136_JA_14":
                return new CardInfo_136_JA_14();
            case "137_JA_14":
                return new CardInfo_137_JA_14();
            case "138_JA_14":
                return new CardInfo_138_JA_14();
            case "139_JA_14":
                return new CardInfo_139_JA_14();
            case "140_JA_14":
                return new CardInfo_140_JA_14();
            case "141_JA_14":
                return new CardInfo_141_JA_14();
            case "142_JA_14":
                return new CardInfo_142_JA_14();
            case "143_JA_14":
                return new CardInfo_143_JA_14();
            case "144_JA_14":
                return new CardInfo_144_JA_14();
            case "145_JA_14":
                return new CardInfo_145_JA_14();
            case "146_JA_14":
                return new CardInfo_146_JA_14();
            case "147_JA_14":
                return new CardInfo_147_JA_14();
            case "148_JA_14":
                return new CardInfo_148_JA_14();
            case "149_JA_14":
                return new CardInfo_149_JA_14();
            case "150_JA_14":
                return new CardInfo_150_JA_14();
            case "151_JA_14":
                return new CardInfo_151_JA_14();
            case "152_JA_14":
                return new CardInfo_152_JA_14();
            case "153_JA_14":
                return new CardInfo_153_JA_14();
            case "154_JA_14":
                return new CardInfo_154_JA_14();
            case "155_JA_14":
                return new CardInfo_155_JA_14();
            case "156_JA_14":
                return new CardInfo_156_JA_14();
            case "157_JA_14":
                return new CardInfo_157_JA_14();
            case "158_JA_14":
                return new CardInfo_158_JA_14();
            case "159_JA_14":
                return new CardInfo_159_JA_14();
            case "160_JA_14":
                return new CardInfo_160_JA_14();
            case "161_JA_14":
                return new CardInfo_161_JA_14();
            case "162_JA_14":
                return new CardInfo_162_JA_14();
            case "163_JA_14":
                return new CardInfo_163_JA_14();
            case "164_JA_14":
                return new CardInfo_164_JA_14();
            case "165_JA_14":
                return new CardInfo_165_JA_14();
            case "166_JA_14":
                return new CardInfo_166_JA_14();
            case "167_JA_14":
                return new CardInfo_167_JA_14();
            case "168_JA_14":
                return new CardInfo_168_JA_14();
            case "169_JA_14":
                return new CardInfo_169_JA_14();
            case "170_JA_14":
                return new CardInfo_170_JA_14();
            case "171_JA_14":
                return new CardInfo_171_JA_14();
            case "172_JA_14":
                return new CardInfo_172_JA_14();
            case "173_JA_14":
                return new CardInfo_173_JA_14();
            case "174_JA_14":
                return new CardInfo_174_JA_14();
            case "175_JA_14":
                return new CardInfo_175_JA_14();
            case "176_JA_14":
                return new CardInfo_176_JA_14();
            case "177_JA_14":
                return new CardInfo_177_JA_14();
            case "178_JA_14":
                return new CardInfo_178_JA_14();
            case "179_JA_14":
                return new CardInfo_179_JA_14();
            case "180_JA_14":
                return new CardInfo_180_JA_14();
            case "181_JA_14":
                return new CardInfo_181_JA_14();
            case "182_JA_14":
                return new CardInfo_182_JA_14();
            case "183_JA_14":
                return new CardInfo_183_JA_14();
            case "184_JA_14":
                return new CardInfo_184_JA_14();
            case "185_JA_14":
                return new CardInfo_185_JA_14();
            case "186_JA_14":
                return new CardInfo_186_JA_14();
            case "187_JA_14":
                return new CardInfo_187_JA_14();
            case "188_JA_14":
                return new CardInfo_188_JA_14();
            case "189_JA_14":
                return new CardInfo_189_JA_14();
            case "190_JA_14":
                return new CardInfo_190_JA_14();
            case "191_JA_14":
                return new CardInfo_191_JA_14();
            case "192_JA_14":
                return new CardInfo_192_JA_14();
            case "193_JA_14":
                return new CardInfo_193_JA_14();
            case "194_JA_14":
                return new CardInfo_194_JA_14();
            case "195_JA_14":
                return new CardInfo_195_JA_14();
            case "196_JA_14":
                return new CardInfo_196_JA_14();
            case "197_JA_14":
                return new CardInfo_197_JA_14();
            case "198_JA_14":
                return new CardInfo_198_JA_14();
            case "199_JA_14":
                return new CardInfo_199_JA_14();
            case "200_JA_14":
                return new CardInfo_200_JA_14();
            case "201_JA_14":
                return new CardInfo_201_JA_14();
            case "202_JA_14":
                return new CardInfo_202_JA_14();
            case "203_JA_14":
                return new CardInfo_203_JA_14();
            case "204_JA_14":
                return new CardInfo_204_JA_14();
            case "205_JA_14":
                return new CardInfo_205_JA_14();
            case "206_JA_14":
                return new CardInfo_206_JA_14();
            case "207_JA_14":
                return new CardInfo_207_JA_14();
            case "208_JA_14":
                return new CardInfo_208_JA_14();
            case "209_JA_14":
                return new CardInfo_209_JA_14();
            case "210_JA_14":
                return new CardInfo_210_JA_14();
            case "211_JA_14":
                return new CardInfo_211_JA_14();
            case "212_JA_14":
                return new CardInfo_212_JA_14();
            case "213_JA_14":
                return new CardInfo_213_JA_14();
            case "214_JA_14":
                return new CardInfo_214_JA_14();
            case "215_JA_14":
                return new CardInfo_215_JA_14();
            case "216_JA_14":
                return new CardInfo_216_JA_14();
            case "217_JA_14":
                return new CardInfo_217_JA_14();
            case "218_JA_14":
                return new CardInfo_218_JA_14();
            case "219_JA_14":
                return new CardInfo_219_JA_14();
            case "220_JA_14":
                return new CardInfo_220_JA_14();
            case "221_JA_14":
                return new CardInfo_221_JA_14();
            case "222_JA_14":
                return new CardInfo_222_JA_14();
            case "223_JA_14":
                return new CardInfo_223_JA_14();
            case "224_JA_14":
                return new CardInfo_224_JA_14();
            case "225_JA_14":
                return new CardInfo_225_JA_14();
            case "226_JA_14":
                return new CardInfo_226_JA_14();
            case "227_JA_14":
                return new CardInfo_227_JA_14();
            case "228_JA_14":
                return new CardInfo_228_JA_14();
            case "229_JA_14":
                return new CardInfo_229_JA_14();
            case "230_JA_14":
                return new CardInfo_230_JA_14();
            case "231_JA_14":
                return new CardInfo_231_JA_14();
            case "232_JA_14":
                return new CardInfo_232_JA_14();
            case "233_JA_14":
                return new CardInfo_233_JA_14();
            case "234_JA_14":
                return new CardInfo_234_JA_14();
            case "235_JA_14":
                return new CardInfo_235_JA_14();
            case "236_JA_14":
                return new CardInfo_236_JA_14();
            case "237_JA_14":
                return new CardInfo_237_JA_14();
            case "238_JA_14":
                return new CardInfo_238_JA_14();
            case "239_JA_14":
                return new CardInfo_239_JA_14();
            case "240_JA_14":
                return new CardInfo_240_JA_14();
            case "241_JA_14":
                return new CardInfo_241_JA_14();
            case "242_JA_14":
                return new CardInfo_242_JA_14();
        }
        return new CardInfo();
    }
}
