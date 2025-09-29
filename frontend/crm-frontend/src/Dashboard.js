import React, { useEffect, useState } from 'react';
import api from './api';
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, Legend } from 'recharts';

const Dashboard = () => {
  const [opportunitiesData, setOpportunitiesData] = useState([]);

  useEffect(() => {
    const fetchData = async () => {
      try {
        const response = await api.get('/reports/opportunities/status');
        setOpportunitiesData(response.data);
      } catch (error) {
        console.error('Error fetching data', error);
      }
    };
    fetchData();
  }, []);

  return (
    <div>
      <h1>Dashboard</h1>
      <BarChart width={600} height={300} data={opportunitiesData}>
        <CartesianGrid strokeDasharray="3 3" />
        <XAxis dataKey="Status" />
        <YAxis />
        <Tooltip />
        <Legend />
        <Bar dataKey="Count" fill="#8884d8" />
      </BarChart>
    </div>
  );
};

export default Dashboard;
