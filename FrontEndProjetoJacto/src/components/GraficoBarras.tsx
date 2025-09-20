import React from 'react';
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer } from 'recharts';
import { DadosPorEstado } from '../types/DadosAgricolas';

interface GraficoBarrasProps {
  dados: DadosPorEstado[];
}

const GraficoBarras: React.FC<GraficoBarrasProps> = ({ dados }) => {
  if (!dados || dados.length === 0) {
    return (
      <div className="grafico-container">
        <h2>Quantidade por Estado</h2>
        <div style={{ padding: '20px', textAlign: 'center' }}>
          <p>Nenhum dado disponível para exibição</p>
        </div>
      </div>
    );
  }

  return (
    <div className="grafico-container">
      <h2>Quantidade por Estado</h2>
      <ResponsiveContainer width="100%" height={400}>
        <BarChart
          data={dados}
          margin={{
            top: 20,
            right: 30,
            left: 20,
            bottom: 5,
          }}
        >
          <CartesianGrid strokeDasharray="3 3" />
          <XAxis dataKey="estado" />
          <YAxis />
          <Tooltip 
            formatter={(value: number) => [value.toLocaleString(), 'Quantidade']}
            labelFormatter={(label) => `Estado: ${label}`}
          />
          <Legend />
          <Bar dataKey="quantidade" fill="#8884d8" name="Quantidade" />
        </BarChart>
      </ResponsiveContainer>
    </div>
  );
};

export default GraficoBarras;


