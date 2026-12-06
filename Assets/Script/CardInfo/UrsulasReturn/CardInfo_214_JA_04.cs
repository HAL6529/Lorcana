using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_214_JA_04 : CardInfo
{
    public CardInfo_214_JA_04()
    {
        this.cardNo = "214_JA_04";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "グーフィー";
        this.cardName2 = "スーパーグーフ";
        this.power = 2;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.SamNielson;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Hero };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Rush };
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "突進（このキャラクターはプレイされたターンにチャレンジできる。）\r\n 【スーパーピーナッツパワー】このキャラクターが他のキャラクター１体にチャレンジするたび、ロアを２つ得る。";
    }
}
