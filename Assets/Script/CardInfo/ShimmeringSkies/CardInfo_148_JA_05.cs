using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_148_JA_05 : CardInfo
{
    public CardInfo_148_JA_05()
    {
        this.cardNo = "148_JA_05";
        this.inkCost = 4;
        this.availableInk = false;
        this.cardName1 = "女王";
        this.cardName2 = "会長";
        this.power = 3;
        this.toughness = 2;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.LavaHijzelaarAndEllieHorie;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Villain, EnumController.Class.Queen, EnumController.Class.Sorcerer };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Ward };
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.SnowWhiteAndTheSevenDwarfs;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "魔除（対戦相手はチャレンジ以外でこのキャラクターを選べない。）\r\n 【性悪の会】このキャラクターをプレイしたとき、あなたのデッキの上からカードを３枚見る。《女王》という名前のキャラクター・カードを好きな枚数公開し手札に加えてもよい。残りを好きな順番でデッキの一番下に置く。";
    }
}
