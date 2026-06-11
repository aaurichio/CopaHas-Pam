using AppCopaHAS.Models.DTOs;
using AppCopaHAS.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCopaHAS.ViewModels
{
    public class TabelaViewModel : BaseViewModel
    {
        JogoService _jogoService;

        public ObservableCollection<JogoDTO> Jogos { get; set; }
        public TabelaViewModel()
        {
            _jogoService = new JogoService();
            Jogos = new ObservableCollection<JogoDTO>();
            _ = ObterJogos();
        }

        public async Task ObterJogos()
        {
            try //Junto com o Catch, para evitar que a aplicação trave caso haja algum erro na requisição
            {
                var lista = await _jogoService.GetJogosDTOAsync();
                Jogos.Clear();
                foreach (var item in lista)
                    Jogos.Add(item);

            }
            catch (Exception ex)
            {
                // Captará o erro para exibir em tela
                await Application.Current.MainPage
                    .DisplayAlert("Ops", ex.Message, "Detalhes" + ex.InnerException, "OK");
            }
        }
    }
}
