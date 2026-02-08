using AssemblyDemo;

namespace MyFormApp
{
    public partial class MyClassViewer : Form
    {
        
        public MyClassViewer()
        {
            InitializeComponent();
        }

        private void btnGetMessage_Click(object sender, EventArgs e)
        {
            MyClass myClass = new MyClass();
            //AssemblyDemo.MyClass myClass2 = new AssemblyDemo.MyClass();
            MessageBox.Show(myClass.GetMessage());// + " and " + myClass2.GetMessage()); ;//
            

        }

        public class EventArgs
        {
            public static readonly EventArgs Empty;
            static EventArgs()
            {
                Empty = new EventArgs();
            }
            public EventArgs()
            { }
        }
    }
}
