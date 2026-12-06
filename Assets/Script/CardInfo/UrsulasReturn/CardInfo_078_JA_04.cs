using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_078_JA_04 : CardInfo
{
    public CardInfo_078_JA_04()
    {
        this.cardNo = "078_JA_04";
        this.inkCost = 5;
        this.availableInk = false;
        this.cardName1 = "ジャスミン";
        this.cardName2 = "砂漠の女戦士";
        this.power = 3;
        this.toughness = 3;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.AlicePisoni;
        this.classList = new List<EnumController.Class>() { EnumController.Class.DreamBorn, EnumController.Class.Hero, EnumController.Class.Princess };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Aladdin;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【巧妙なる戦術】このキャラクターをプレイしたとき、またはこれがチャレンジされるたび、各対戦相手はカードを１枚選んで捨てる。";
    }
}
