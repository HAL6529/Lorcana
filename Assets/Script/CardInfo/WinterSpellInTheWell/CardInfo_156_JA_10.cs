using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_156_JA_10 : CardInfo
{
    public CardInfo_156_JA_10()
    {
        this.cardNo = "156_JA_10";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ジュディ・ホップス";
        this.cardName2 = "手がかりの発見者";
        this.power = 3;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.JenniferPark;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Detective };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpellInTheWell;
        this.title = EnumController.Title.Zootopia;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "【徹底捜査】このキャラクターをプレイしたとき、またはこれがクエストするたび、あなたのデッキの上からカードを３枚見る。探偵・キャラクター・カードを１枚公開し手札に加えてもよい。残りを好きな順番でデッキの一番下に置く。";
    }
}
