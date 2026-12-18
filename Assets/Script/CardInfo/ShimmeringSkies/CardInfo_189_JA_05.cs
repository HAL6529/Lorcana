using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_189_JA_05 : CardInfo
{
    public CardInfo_189_JA_05()
    {
        this.cardNo = "189_JA_05";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ねぼすけ";
        this.cardName2 = "鈍重なる騎士";
        this.power = 3;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MarianaMoreno;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Ally, EnumController.Class.Knight, EnumController.Class.SevenDwarfs };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.SleepingBeauty;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【姫君に捧げる勇姿】あなたの場に《白雪姫》という名前のキャラクターがいる間、このキャラクターは護衛を得る。（あなたのキャラクターにチャレンジする対戦相手のキャラクターは、可能なら護衛を持つキャラクターを選ぶ。）";
    }
}
