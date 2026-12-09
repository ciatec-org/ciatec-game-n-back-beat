using System.IO;
using NUnit.Framework;
using Ritmo.Editor;

namespace Ritmo.Tests.EditMode
{
    public class WindowsBuildTests
    {
        private static readonly string ProjectRoot =
            Path.Combine(Path.GetTempPath(), "RitmoTeste", "Ritmo");

        [Test]
        public void PastaDeSaida_FicaForaDaPastaDoProjeto()
        {
            string output = Path.GetFullPath(WindowsBuild.ResolveOutputFolder(ProjectRoot));
            string root = Path.GetFullPath(ProjectRoot) + Path.DirectorySeparatorChar;

            Assert.IsFalse(output.StartsWith(root), $"{output} está dentro de {root}");
        }

        [Test]
        public void PastaDeSaida_ComBarraNoFimDaRaiz_FicaForaDoProjeto()
        {
            string withSlash = ProjectRoot + Path.DirectorySeparatorChar;

            Assert.AreEqual(
                WindowsBuild.ResolveOutputFolder(ProjectRoot),
                WindowsBuild.ResolveOutputFolder(withSlash));
        }

        [Test]
        public void CaminhoDoExecutavel_TerminaEmExe_DentroDaPastaDeSaida()
        {
            string exe = WindowsBuild.ResolveExecutablePath(ProjectRoot);

            Assert.AreEqual(".exe", Path.GetExtension(exe));
            Assert.AreEqual(WindowsBuild.ResolveOutputFolder(ProjectRoot), Path.GetDirectoryName(exe));
        }
    }
}
