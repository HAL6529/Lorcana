using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_065_JA_13 : CardInfo
{
    public CardInfo_065_JA_13()
    {
        this.cardNo = "065_JA_13";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "WITH A FEW GOOD FRIENDS";
        this.cardName2 = "ウィズ・ア・フュー・グッド・フレンズ";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.CamKendell;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.SingTogether6 };
        this.expansion = EnumController.Expansion.AttackOfTheVine;
        this.title = EnumController.Title.WinnieThePooh;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "合唱６（あなたやあなたのチームメイトのキャラクターをコストの合計が６以上になるように好きな数(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n プレイヤー１人を選び、そのプレイヤーはあなたの場のキャラクターのインク・タイプの種類と同じ数のカードを引く。";
    }
}
