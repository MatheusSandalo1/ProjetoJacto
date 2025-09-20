import axios from 'axios';
import { DadosAgricolas } from '../types/DadosAgricolas';

const API_BASE_URL = 'http://localhost:5254'; // URL da API .NET

const api = axios.create({
  baseURL: API_BASE_URL,
  timeout: 10000,
});

export const dadosService = {
  async obterDadosAgricolas(): Promise<DadosAgricolas[]> {
    try {
      console.log('Fazendo requisição para:', API_BASE_URL + '/dados');
      const response = await api.get<any>('/dados');
      console.log('Resposta da API:', response.data);
      
      // A API retorna os dados dentro de um objeto com propriedade 'value'
      const dadosArray = response.data.value || response.data;
      console.log('Array de dados extraído:', dadosArray);
      
      // Os dados já estão no formato correto (camelCase), não precisamos mapear
      const dadosMapeados = dadosArray.map((item: any) => ({
        estado: item.estado,
        produto: item.produto,
        quantidade: item.quantidade
      }));
      
      console.log('Dados mapeados:', dadosMapeados);
      return dadosMapeados;
    } catch (error) {
      console.error('Erro ao buscar dados agrícolas:', error);
      throw error;
    }
  }
};
