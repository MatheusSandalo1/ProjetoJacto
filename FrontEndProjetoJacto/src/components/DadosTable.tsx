import React from 'react';
import { DadosAgricolas } from '../types/DadosAgricolas';

interface DadosTableProps {
  dados: DadosAgricolas[];
}

const DadosTable: React.FC<DadosTableProps> = ({ dados }) => {
  // Ordenar dados por estado (alfabeticamente)
  const dadosOrdenados = dados && dados.length > 0 
    ? [...dados].sort((a, b) => a.estado.localeCompare(b.estado))
    : [];

  return (
    <div className="table-container">
      <h2>Dados Agrícolas</h2>
      <table className="dados-table">
        <thead>
          <tr>
            <th>Estado</th>
            <th>Produto</th>
            <th>Quantidade</th>
          </tr>
        </thead>
        <tbody>
          {dadosOrdenados.length > 0 ? dadosOrdenados.map((dado, index) => (
            <tr key={index}>
              <td>{dado.estado}</td>
              <td>{dado.produto}</td>
              <td>{dado.quantidade?.toLocaleString() || '0'}</td>
            </tr>
          )) : (
            <tr>
              <td colSpan={3} style={{textAlign: 'center', padding: '20px'}}>
                Nenhum dado disponível
              </td>
            </tr>
          )}
        </tbody>
      </table>
    </div>
  );
};

export default DadosTable;
