using UnityEngine;
using Vbmg.InSet.Core;
using Vbmg.InSet.Gameplay;
using Vbmg.InSet.Player;

namespace Vbmg.InSet.Bootstrap
{
    public sealed class Prototype07Bootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoCreate()
        {
            if (FindFirstObjectByType<Prototype07Bootstrap>() != null || FindFirstObjectByType<ShiftDirector>() != null) return;
            new GameObject("VBMG_Prototype07_Bootstrap").AddComponent<Prototype07Bootstrap>();
        }

        void Awake(){ if(FindFirstObjectByType<ShiftDirector>()==null) Build(); }

        void Build()
        {
            RenderSettings.ambientLight=new Color(.38f,.40f,.37f);
            var sun=new GameObject("FluorescentDirectional").AddComponent<Light>(); sun.type=LightType.Directional;sun.intensity=1.05f;sun.transform.rotation=Quaternion.Euler(55,-25,0);
            Block("Floor",new Vector3(0,-.15f,2),new Vector3(16,.3f,18),new Color(.34f,.36f,.32f));
            Block("BackWall",new Vector3(0,2.5f,10.8f),new Vector3(16,5,.25f),new Color(.55f,.54f,.47f));
            Block("LeftWall",new Vector3(-8,2.5f,2),new Vector3(.25f,5,18),new Color(.50f,.52f,.47f));
            Block("RightWall",new Vector3(8,2.5f,2),new Vector3(.25f,5,18),new Color(.50f,.52f,.47f));
            Block("ReceptionCounter",new Vector3(0,.75f,.4f),new Vector3(8,1.5f,1),new Color(.26f,.22f,.18f));
            Block("Archive",new Vector3(6,1.6f,6.5f),new Vector3(2,3.2f,.7f),new Color(.19f,.23f,.20f));
            Block("DIBO_Terminal",new Vector3(-6,1.1f,6),new Vector3(1.6f,2.2f,1),new Color(.10f,.17f,.20f));
            Block("KeyCabinet",new Vector3(-6,1.3f,1.8f),new Vector3(1.4f,2.6f,.6f),new Color(.20f,.24f,.25f));
            CreatePlayer("Player_Admin",new Vector3(-1.5f,.1f,-4),RoleId.Administrator);
            CreatePlayer("Player_Inspector",new Vector3(1.5f,.1f,-4),RoleId.ComplectInspector,false);
            var systems=new GameObject("GameSystems"); systems.AddComponent<ShiftDirector>();
            CreateDecisionButton(new Vector3(-2.7f,1.58f,.15f),DecisionType.Approve,new Color(.18f,.60f,.24f));
            CreateDecisionButton(new Vector3(-.9f,1.58f,.15f),DecisionType.Deny,new Color(.72f,.16f,.13f));
            CreateDecisionButton(new Vector3(.9f,1.58f,.15f),DecisionType.SendAway,new Color(.48f,.20f,.62f));
            CreateDecisionButton(new Vector3(2.7f,1.58f,.15f),DecisionType.PlusMinus,new Color(.86f,.56f,.12f));
        }

        static void CreatePlayer(string name,Vector3 pos,RoleId role,bool active=true)
        {
            var player=new GameObject(name);player.transform.position=pos;player.SetActive(active);
            var cc=player.AddComponent<CharacterController>();cc.height=1.8f;cc.radius=.32f;cc.center=new Vector3(0,.9f,0);
            var camGo=new GameObject("Camera");camGo.transform.SetParent(player.transform,false);camGo.transform.localPosition=new Vector3(0,1.62f,0);camGo.AddComponent<Camera>();camGo.AddComponent<AudioListener>();
            player.AddComponent<FirstPersonMotor>();player.AddComponent<PlayerInteractor>();var ability=player.AddComponent<RoleAbilityController>();
            typeof(RoleAbilityController).GetField("role",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)?.SetValue(ability,role);
        }

        static void CreateDecisionButton(Vector3 pos,DecisionType decision,Color color)
        {
            var go=Block("Decision_"+decision,pos,new Vector3(1.4f,.18f,.6f),color);var b=go.AddComponent<Vbmg.InSet.UI.DecisionButton>();
            typeof(Vbmg.InSet.UI.DecisionButton).GetField("decision",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)?.SetValue(b,decision);
        }
        static GameObject Block(string name,Vector3 position,Vector3 scale,Color color){var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.position=position;go.transform.localScale=scale;var mat=new Material(Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard"));mat.color=color;go.GetComponent<Renderer>().material=mat;return go;}
    }
}
