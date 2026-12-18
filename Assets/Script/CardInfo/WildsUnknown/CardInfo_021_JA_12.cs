using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_021_JA_12 : CardInfo
{
    public CardInfo_021_JA_12()
    {
        this.cardNo = "021_JA_12";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ウッディ";
        this.cardName2 = "おもちゃのリーダー";
        this.power = 3;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MaxUlichney;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Toy };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.ToyStory;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【家に帰ろうぜ】このキャラクターをプレイしたとき、あなたのデッキの上からカードを４枚見る。トイ・キャラクター・カード１枚か《アンディの部屋》という名前のロケーション・カード１枚を公開し手札に加えてもよい。残りを好きな順番でデッキの一番下に置く。";
    }
}
