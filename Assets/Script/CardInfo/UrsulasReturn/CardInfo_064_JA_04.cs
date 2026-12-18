using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_064_JA_04 : CardInfo
{
    public CardInfo_064_JA_04()
    {
        this.cardNo = "064_JA_04";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "神秘の薔薇";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.OliverDesiree;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.BeautyAndTheBeast;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【カラミティからの解放】このアイテムを退場させる ： 《野獣》という名前のキャラクター１体を選び、このターン、+２(ロア値)する。あなたの場に《ベル》という名前のキャラクターがいるなら、キャラクター１体を選び、そのキャラクターからダメージ・カウンターを３つまで、選んだ対戦相手のキャラクター１体に移動する。";
    }
}
