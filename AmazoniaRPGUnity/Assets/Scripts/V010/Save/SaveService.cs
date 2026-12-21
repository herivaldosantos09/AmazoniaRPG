using System;
using System.IO;
using UnityEngine;

namespace AmazoniaRPG.V010
{
    /// <summary>
    /// Save/Load local em JSON em Application.persistentDataPath.
    /// Escrita atômica (arquivo temporário + substituição) para não corromper o save.
    /// </summary>
    public class SaveService
    {
        public const string FileName = "amazonia_v010_save.json";
        public string FilePath { get; }

        public SaveService(string directory = null)
        {
            FilePath = Path.Combine(string.IsNullOrEmpty(directory) ? Application.persistentDataPath : directory, FileName);
        }

        public bool HasSave() => File.Exists(FilePath);

        public bool Save(SaveData data)
        {
            if (data == null) return false;
            string tmp = FilePath + ".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                File.WriteAllText(tmp, JsonUtility.ToJson(data, true));
                if (File.Exists(FilePath)) File.Delete(FilePath);
                File.Move(tmp, FilePath);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveService] Falha ao salvar em {FilePath}: {e.Message}");
                return false;
            }
        }

        /// <summary>Carrega o save. Retorna null se não existir ou estiver corrompido.</summary>
        public SaveData Load()
        {
            if (!HasSave()) return null;
            try
            {
                var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
                if (data == null || data.version <= 0 || data.version > SaveData.CurrentVersion)
                {
                    Debug.LogWarning("[SaveService] Save inválido ou de versão desconhecida; ignorado.");
                    return null;
                }
                return data;
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveService] Falha ao carregar {FilePath}: {e.Message}");
                return null;
            }
        }

        public void Delete()
        {
            try { if (HasSave()) File.Delete(FilePath); }
            catch (Exception e) { Debug.LogError($"[SaveService] Falha ao apagar save: {e.Message}"); }
        }
    }
}
