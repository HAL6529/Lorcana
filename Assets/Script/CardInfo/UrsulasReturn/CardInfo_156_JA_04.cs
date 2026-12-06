using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_156_JA_04 : CardInfo
{
    public CardInfo_156_JA_04()
    {
        this.cardNo = "156_JA_04";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "女王";
        this.cardName2 = "占術師";
        this.power = 3;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MelMilton;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Villain, EnumController.Class.Queen, EnumController.Class.Sorcerer };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.SnowWhiteAndTheSevenDwarfs;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "【呪文書の紐解き】(エグザード)：あなたのデッキの上からカードを４枚見る。アイテム・カードを１枚公開し手札に加えてもよい。そのアイテムがコスト３以下なら、代わりに「そのアイテムをコストを支払わずにプレイする。それはエグザートで場に出る。」をしてもよい。残りを好きな順番でデッキの一番下に置く。";
    }
}
