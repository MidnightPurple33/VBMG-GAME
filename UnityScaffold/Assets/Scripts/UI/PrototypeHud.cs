using System.Collections.Generic;
using UnityEngine;
using Vbmg.InSet.Core;
using Vbmg.InSet.Gameplay;

namespace Vbmg.InSet.UI
{
    public sealed class PrototypeHud : MonoBehaviour
    {
        readonly Queue<string> logLines = new();
        GUIStyle titleStyle;
        GUIStyle bodyStyle;
        PrototypeGameState state;

        void Start()
        {
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true, normal = { textColor = Color.white } };
            var manager = ShiftPrototypeManager.Instance;
            if (manager != null)
            {
                state = manager.State.Clone();
                manager.StateChanged += s => state = s;
                manager.Log += AddLog;
            }
        }

        void AddLog(string line)
        {
            logLines.Enqueue(line);
            while (logLines.Count > 6) logLines.Dequeue();
        }

        void OnGUI()
        {
            if (state == null) return;
            GUI.Box(new Rect(16, 16, 340, 160), string.Empty);
            GUI.Label(new Rect(28, 24, 300, 30), "ВБ МГ: В КОМПЛЕКТЕ — 0.6", titleStyle);
            GUI.Label(new Rect(28, 56, 300, 100), $"Постук: {state.Postuk}\nКомплект команды: {state.TeamSet}\nОбработано: {state.Processed}  Верно: {state.Correct}  Ошибки: {state.Errors}\nСредства: {state.Money}", bodyStyle);

            GUI.Box(new Rect(16, Screen.height - 180, 520, 164), string.Empty);
            var y = Screen.height - 170;
            foreach (var line in logLines)
            {
                GUI.Label(new Rect(28, y, 495, 36), line, bodyStyle);
                y += 24;
            }
            GUI.Label(new Rect(Screen.width - 430, 20, 410, 70), "WASD — движение | E — взаимодействие\nF — бросить документ | Shift — ускорение", bodyStyle);
        }
    }
}
