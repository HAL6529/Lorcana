using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_155_JA_11 : CardInfo
{
    public CardInfo_155_JA_11()
    {
        this.cardNo = "155_JA_11";
        this.inkCost = 5;
        this.availableInk = true;
        this.cardName1 = "モアナ";
        this.cardName2 = "好奇心旺盛な探検家";
        this.power = 4;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.RizalBadar;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Princess };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpell;
        this.title = EnumController.Title.Moana;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "【ご先祖さまの遺産】あなたは自分の捨て札からカードをインクにできる。（メインフェイズにカードをインクウェルに置く通常の手順で、捨て札からインクウェル・シンボルを持つカードを裏向きで置ける。）";
    }
}
