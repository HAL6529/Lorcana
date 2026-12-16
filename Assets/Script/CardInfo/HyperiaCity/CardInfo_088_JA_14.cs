using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_088_JA_14 : CardInfo
{
    public CardInfo_088_JA_14()
    {
        this.cardNo = "088_JA_14";
        this.inkCost = 6;
        this.availableInk = false;
        this.cardName1 = "ドン・カルナージ";
        this.cardName2 = "華麗なる海賊";
        this.power = 3;
        this.toughness = 6;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.BrianWeisz;
        this.classList = new List<EnumController.Class>() { EnumController.Class.DreamBorn, EnumController.Class.Villain, EnumController.Class.Prince, EnumController.Class.Pirate};
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift4 };
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.TaleSpin;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "変身４（４(インク)を支払うことであなたの《ドン・カルナージ》の上にこのカードをプレイしてもよい。）\r\n 【鳴り物入りの登場】このキャラクターをプレイしたとき、対戦相手の各キャラクターに１ダメージを与える。このダメージは耐久によって減らされない。\r\n 【キザな気取り屋】このキャラクターがエグザートしている間、ダメージを受けている対戦相手のキャラクターは -１(ロア値)される。";
    }
}
