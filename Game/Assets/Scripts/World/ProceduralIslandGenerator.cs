using UnityEngine;

namespace BattleZone.World
{
    public sealed class ProceduralIslandGenerator : MonoBehaviour
    {
        [SerializeField] private int seed = 4207;
        [SerializeField] private int treeCount = 140;
        [SerializeField] private int houseCount = 12;
        [SerializeField] private float islandSize = 420f;
        [SerializeField] private Material landMaterial;
        [SerializeField] private Material waterMaterial;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureIsland()
        {
            if (FindObjectOfType<ProceduralIslandGenerator>() != null) return;
            new GameObject("BZX Island Blockout").AddComponent<ProceduralIslandGenerator>();
        }

        private void Start()
        {
            Random.InitState(seed);
            BuildLand();
            BuildWater();
            BuildRoads();
            BuildHills();
            BuildTrees();
            BuildHouses();
            BuildLighting();
        }

        private Material MakeMaterial(Color color, float metallic = 0f, float smoothness = .25f)
        {
            var shader = Shader.Find("Standard");
            var material = new Material(shader) { color = color };
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Glossiness", smoothness);
            return material;
        }

        private void BuildLand()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Island ground blockout";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = Vector3.one * (islandSize / 10f);
            ground.GetComponent<Renderer>().sharedMaterial = landMaterial != null ? landMaterial : MakeMaterial(new Color(.20f,.32f,.18f));
        }

        private void BuildWater()
        {
            var water = GameObject.CreatePrimitive(PrimitiveType.Plane);
            water.name = "Coastal water blockout";
            water.transform.position = new Vector3(0,-.25f,0);
            water.transform.localScale = Vector3.one * (islandSize / 5.8f);
            water.GetComponent<Renderer>().sharedMaterial = waterMaterial != null ? waterMaterial : MakeMaterial(new Color(.025f,.25f,.38f),.72f,.88f);
            var islandCore = GameObject.CreatePrimitive(PrimitiveType.Plane);
            islandCore.name = "Raised island playable area";
            islandCore.transform.position = new Vector3(0,.12f,0);
            islandCore.transform.localScale = Vector3.one * (islandSize / 10f);
            islandCore.GetComponent<Renderer>().sharedMaterial = landMaterial != null ? landMaterial : MakeMaterial(new Color(.20f,.32f,.18f));
        }

        private void BuildRoads()
        {
            var roadMaterial = MakeMaterial(new Color(.12f,.13f,.14f),0f,.15f);
            CreateBlock("Main road", new Vector3(0,.18f,0), new Vector3(14,.25f,islandSize*.82f), roadMaterial);
            CreateBlock("Cross road", new Vector3(0,.19f,0), new Vector3(islandSize*.78f,.25f,12), roadMaterial);
        }

        private void BuildHills()
        {
            var hillMaterial = MakeMaterial(new Color(.24f,.34f,.20f));
            for (int i=0;i<18;i++)
            {
                Vector2 p = Random.insideUnitCircle * (islandSize*.40f);
                float radius = Random.Range(18f,42f);
                var hill = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                hill.name = "Terrain hill blockout";
                hill.transform.position = new Vector3(p.x,radius*.18f,p.y);
                hill.transform.localScale = new Vector3(radius*1.8f,radius*.65f,radius*1.6f);
                hill.GetComponent<Renderer>().sharedMaterial = hillMaterial;
            }
        }

        private void BuildTrees()
        {
            var trunk = MakeMaterial(new Color(.20f,.12f,.065f));
            var leaves = MakeMaterial(new Color(.07f,.25f,.12f));
            for(int i=0;i<treeCount;i++)
            {
                Vector2 p=Random.insideUnitCircle*(islandSize*.44f);
                if(Mathf.Abs(p.x)<18f||Mathf.Abs(p.y)<16f) continue;
                var root=new GameObject("Tree blockout");
                root.transform.position=new Vector3(p.x,0,p.y);
                var stem=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                stem.transform.SetParent(root.transform,false); stem.transform.localPosition=Vector3.up*2f; stem.transform.localScale=new Vector3(.45f,2f,.45f);
                stem.GetComponent<Renderer>().sharedMaterial=trunk;
                var crown=GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.transform.SetParent(root.transform,false); crown.transform.localPosition=Vector3.up*5f; crown.transform.localScale=Vector3.one*5.5f;
                crown.GetComponent<Renderer>().sharedMaterial=leaves;
            }
        }

        private void BuildHouses()
        {
            var wall=MakeMaterial(new Color(.48f,.43f,.34f));
            var roof=MakeMaterial(new Color(.12f,.15f,.18f),.1f,.35f);
            var floor=MakeMaterial(new Color(.30f,.27f,.22f));
            for(int i=0;i<houseCount;i++)
            {
                Vector3 p=new Vector3(Random.Range(-islandSize*.35f,islandSize*.35f),.3f,Random.Range(-islandSize*.35f,islandSize*.35f));
                if(Mathf.Abs(p.x)<28f||Mathf.Abs(p.z)<28f) p+=new Vector3(42,0,42);
                var house=new GameObject("Enterable house blockout "+(i+1));
                CreateBlock("Interior floor",p+Vector3.up*.15f,new Vector3(12,.3f,10),floor,house.transform);
                CreateBlock("Back wall",p+new Vector3(0,2.8f,-4.9f),new Vector3(12,5, .25f),wall,house.transform);
                CreateBlock("Left wall",p+new Vector3(-5.9f,2.8f,0),new Vector3(.25f,5,10),wall,house.transform);
                CreateBlock("Right wall",p+new Vector3(5.9f,2.8f,0),new Vector3(.25f,5,10),wall,house.transform);
                CreateBlock("Front wall left",p+new Vector3(-3.9f,2.8f,4.9f),new Vector3(4.2f,5,.25f),wall,house.transform);
                CreateBlock("Front wall right",p+new Vector3(3.9f,2.8f,4.9f),new Vector3(4.2f,5,.25f),wall,house.transform);
                CreateBlock("Front lintel",p+new Vector3(0,4.65f,4.9f),new Vector3(3.6f,1.3f,.25f),wall,house.transform);
                CreateBlock("Roof",p+Vector3.up*5.5f,new Vector3(13,.8f,11),roof,house.transform);
                var hinge=new GameObject("Door hinge");
                hinge.transform.SetParent(house.transform,false);
                hinge.transform.position=p+new Vector3(-1.7f,0,4.9f);
                hinge.AddComponent<DoorInteractable>();
                var panel=GameObject.CreatePrimitive(PrimitiveType.Cube);
                panel.name="Interactive door panel";
                panel.transform.SetParent(hinge.transform,false);
                panel.transform.localPosition=new Vector3(.85f,1.3f,0);
                panel.transform.localScale=new Vector3(1.7f,2.6f,.22f);
                panel.GetComponent<Renderer>().sharedMaterial=MakeMaterial(new Color(.22f,.12f,.07f));
            }
        }

        private void CreateBlock(string name,Vector3 position,Vector3 scale,Material material,Transform parent=null)
        {
            var block=GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name=name; block.transform.position=position; block.transform.localScale=scale;
            if(parent!=null) block.transform.SetParent(parent,true);
            block.GetComponent<Renderer>().sharedMaterial=material;
        }

        private void BuildLighting()
        {
            var sun=new GameObject("BZX Sun");
            var light=sun.AddComponent<Light>();
            light.type=LightType.Directional; light.intensity=1.15f; light.shadows=LightShadows.Soft;
            sun.transform.rotation=Quaternion.Euler(48f,-32f,0f);
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=new Color(.32f,.42f,.55f);
            RenderSettings.ambientEquatorColor=new Color(.24f,.29f,.32f);
            RenderSettings.ambientGroundColor=new Color(.12f,.15f,.11f);
        }
    }
}
