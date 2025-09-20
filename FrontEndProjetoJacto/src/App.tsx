import React, { useState, useEffect } from 'react';
import { DadosAgricolas, DadosPorEstado } from './types/DadosAgricolas';
import { dadosService } from './services/api';
import DadosTable from './components/DadosTable';
import GraficoBarras from './components/GraficoBarras';
import './App.css';

function App() {
  const [dados, setDados] = useState<DadosAgricolas[]>([]);
  const [dadosPorEstado, setDadosPorEstado] = useState<DadosPorEstado[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const carregarDados = async () => {
      try {
        setLoading(true);
        const dadosAgricolas = await dadosService.obterDadosAgricolas();
        setDados(dadosAgricolas);
        
        // Agrupar dados por estado
        const agrupados = dadosAgricolas.reduce((acc, dado) => {
          const estadoExistente = acc.find(item => item.estado === dado.estado);
          if (estadoExistente) {
            estadoExistente.quantidade += dado.quantidade;
          } else {
            acc.push({ estado: dado.estado, quantidade: dado.quantidade });
          }
          return acc;
        }, [] as DadosPorEstado[]);
        
        setDadosPorEstado(agrupados);
      } catch (err) {
        setError('Erro ao carregar dados da API');
        console.error(err);
      } finally {
        setLoading(false);
      }
    };

    carregarDados();
  }, []);

  if (loading) {
    return (
      <div className="app">
        <div className="loading">
          <h1>Carregando dados...</h1>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="app">
        <div className="error">
          <h1>Erro</h1>
          <p>{error}</p>
          <button onClick={() => window.location.reload()}>
            Tentar Novamente
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="app">
      <header className="app-header">
        <h1>Dashboard Agrícola - Projeto Jacto</h1>
        <p>Visualização de dados agrícolas por estado e produto</p>
      </header>
      
      <main className="app-main">
        <div className="grafico-section">
          <GraficoBarras dados={dadosPorEstado} />
        </div>
        
        <div className="tabela-section">
          <DadosTable dados={dados} />
        </div>
      </main>
    </div>
  );
}

export default App;