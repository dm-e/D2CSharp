using System;
using static System.SystemInterface;
using static Virtualconstructor.VirtualconstructorImplementation;
using static Virtualconstructor.VirtualconstructorInterface;


namespace Virtualconstructor
{



    public class VirtualconstructorInterface
    {
        public static bool VcRunAllTests()
        {
            bool result = false;
            bool TestPassed = false;
            result = true;

            // Evaluate every test separately, even if an earlier test failed.
            TestPassed = VcTestDrawerDirect();
            result = result && TestPassed;
            TestPassed = VcTestDrawerClassReference();
            result = result && TestPassed;
            TestPassed = VcTestDrawerWithoutInitialization();
            result = result && TestPassed;
            return result;
        }

    } // class VirtualconstructorInterface


    file class VirtualconstructorImplementation
    {


        public class TVcDrawer : TObject
        {
            private int FScale;

            protected virtual int InitialScale()
            {
                int result = 0;
                result = 0;
                return result;
            }
            [global::System.DelphiVirtualConstructor("CREATE", false)]
            public TVcDrawer(bool AInitialize)
            {
                ;
                if (AInitialize)
                    FScale = InitialScale() + 1;
            }
            /*property Scale : int read FScale;*/
            public int Scale
            {
                get
                {
                    return FScale;
                }
            }

            public TVcDrawer()
            {
            }
        }

        public class TVcScaledDrawer : TVcDrawer
        {

            protected override int InitialScale()
            {
                int result = 0;
                result = 7;
                return result;
            }

            public TVcScaledDrawer(bool AInitialize) : base(AInitialize) { }
            public TVcScaledDrawer()
            {
            }
        }

        // ClassRef<TVcDrawer> TVcDrawerClass;

        public static bool VcTestDrawerDirect()
        {
            bool result = false;
            TVcScaledDrawer Drawer = default;
            try
            {
                Drawer = new TVcScaledDrawer(true);
                try
                {
                    result = Drawer.Scale == 8;
                }
                finally
                {
                    TObject.Free(Drawer);
                }
            }
            catch
            {
                result = false;
            }
            return result;
        }

        public static bool VcTestDrawerClassReference()
        {
            bool result = false;
            TClass DrawerClass = default;
            TVcDrawer Drawer = default;
            try
            {
                DrawerClass = TClass.Of<TVcScaledDrawer>();
                Drawer = DrawerClass.Create<TVcDrawer>(new global::System.Type[] { typeof(bool) }, new object[] { (bool)(true) }, true);
                try
                {
                    result = Drawer.Scale == 8;
                }
                finally
                {
                    TObject.Free(Drawer);
                }
            }
            catch
            {
                result = false;
            }
            return result;
        }

        public static bool VcTestDrawerWithoutInitialization()
        {
            bool result = false;
            TClass DrawerClass = default;
            TVcDrawer Drawer = default;
            try
            {
                DrawerClass = TClass.Of<TVcScaledDrawer>();
                Drawer = DrawerClass.Create<TVcDrawer>(new global::System.Type[] { typeof(bool) }, new object[] { (bool)(false) }, true);
                try
                {
                    result = Drawer.Scale == 0;
                }
                finally
                {
                    TObject.Free(Drawer);
                }
            }
            catch
            {
                result = false;
            }
            return result;
        }
    } // class VirtualconstructorImplementation

}  // namespace Virtualconstructor

