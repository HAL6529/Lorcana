using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_186_JA_05 : CardInfo
{
    public CardInfo_186_JA_05()
    {
        this.cardNo = "186_JA_05";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "おこりんぼ";
        this.cardName2 = "懐疑なる騎士";
        this.power = 3;
        this.toughness = 1;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.AlicePisoni;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Ally, EnumController.Class.Knight, EnumController.Class.SevenDwarfs };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.SnowWhiteAndTheSevenDwarfs;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "【活力の恩寵】あなたの騎士・キャラクターはロケーションにいる間、耐久+２を得る。（耐久+２を持つキャラクターに与えられるダメージは２減る。）\r\n 【爆速の歩法】あなたのターンの間、このキャラクターは回避を得る。（このキャラクターは回避を持つキャラクターにチャレンジできる。）";
    }
}
