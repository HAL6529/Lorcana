using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_123_JA_04 : CardInfo
{
    public CardInfo_123_JA_04()
    {
        this.cardNo = "123_JA_04";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "シスー";
        this.cardName2 = "大胆不敵な来訪者";
        this.power = 1;
        this.toughness = 1;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.OttoParedes;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Deity, EnumController.Class.Dragon };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Evasive };
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.RayaAndTheLastDragon;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "回避（このキャラクターには回避を持つキャラクターだけがチャレンジできる。）\r\n 【燃え上がろうぜ！】このキャラクターをプレイしたとき、対戦相手の１(攻撃力)以下のキャラクター１体を選び、退場させる。";
    }
}
