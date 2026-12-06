using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_017_JA_04 : CardInfo
{
    public CardInfo_017_JA_04()
    {
        this.cardNo = "017_JA_04";
        this.inkCost = 5;
        this.availableInk = false;
        this.cardName1 = "ミニーマウス";
        this.cardName2 = "銃士隊の勇者";
        this.power = 1;
        this.toughness = 5;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.LeonardoGiammichele;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Hero, EnumController.Class.Musketeer };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>() { EnumController.KeywordAvility.Bodyguard };
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "護衛（このキャラクターをエグザートで場に出してもよい。あなたのキャラクターにチャレンジする対戦相手のキャラクターは、可能なら護衛を持つキャラクターを選ぶ。）\r\n 【ドラマチックな登場】このキャラクターをプレイしたとき、対戦相手の５(攻撃力)以上のキャラクター１体を選び、退場させる。";
    }
}
