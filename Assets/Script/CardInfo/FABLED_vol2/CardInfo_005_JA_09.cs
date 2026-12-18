using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_005_JA_09 : CardInfo
{
    public CardInfo_005_JA_09()
    {
        this.cardNo = "005_JA_09";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ミニーマウス";
        this.cardName2 = "スイート・ハート・プリンセス";
        this.power = 2;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.EllieHorie;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Hero, EnumController.Class.Princess };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber};
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.Fabled_vol2;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "【姫のまごころ】あなたの《ミッキーマウス》という名前のキャラクターは支援を得る。（支援を持つキャラクターがクエストするたび、他のキャラクター１体を選び、このターン、それの(攻撃力)を選んだキャラクターの(攻撃力)に加えてもよい。）\r\n 【おかえりあそばせ】このキャラクターがクエストするたび、エグザートしている５(攻撃力)以上のキャラクター１体を選び、退場させてもよい。";
    }
}
