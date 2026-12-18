using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_214_JA_01 : CardInfo
{
    public CardInfo_214_JA_01()
    {
        this.cardNo = "214_JA_01";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ベル";
        this.cardName2 = "美しいけど変わり者";
        this.power = 2;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.AlicePisoni;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Princess };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.BeautyAndTheBeast;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "【読書家】あなたのターンの間、あなたは追加で手札を１枚インクウェルに裏向きで置いてもよい。（インクウェル・シンボルを見せる。）\r\n 【特にすきなのは！】あなたのインクウェルにカードが１０枚以上ある間、このキャラクターは +４(ロア値)される。";
    }
}
