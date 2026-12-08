using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_181_JA_05 : CardInfo
{
    public CardInfo_181_JA_05()
    {
        this.cardNo = "181_JA_05";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "おとぼけ";
        this.cardName2 = "近々なる騎士";
        this.power = 2;
        this.toughness = 2;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.AlicePisoni;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Ally, EnumController.Class.Knight, EnumController.Class.SevenDwarfs };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.SnowWhiteAndTheSevenDwarfs;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【力を合わせればより強し】このキャラクターをプレイしたとき、あなたの場に他の騎士・キャラクターがいるなら、キャラクター１体かロケーション１つを選び、１ダメージを与えてもよい。";
    }
}
