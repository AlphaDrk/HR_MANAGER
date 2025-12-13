import http from 'k6/http';
import { check, sleep } from 'k6';

/**
 * TEST DE STRESS - Déterminer la limite du système
 * Objectif: Trouver le point de rupture de l'application
 * On augmente progressivement la charge jusqu'à ce que le système échoue
 */

export const options = {
  stages: [
    { duration: '2m', target: 100 },   // Below normal load
    { duration: '5m', target: 100 },
    { duration: '2m', target: 200 },   // Normal load
    { duration: '5m', target: 200 },
    { duration: '2m', target: 300 },   // Around breaking point
    { duration: '5m', target: 300 },
    { duration: '2m', target: 400 },   // Beyond breaking point
    { duration: '5m', target: 400 },
    { duration: '10m', target: 0 },    // Scale down (recovery stage)
  ],
  thresholds: {
    http_req_duration: ['p(99)<3000'], // 99% below 3s (more lenient for stress)
  },
};

const BASE_URL = 'http://localhost:5069/api';

export function setup() {
  const loginRes = http.post(`${BASE_URL}/account/login`, JSON.stringify({
    email: 'admin@hr.com',
    password: 'Admin123!'
  }), {
    headers: { 'Content-Type': 'application/json' },
  });

  const jsonBody = JSON.parse(loginRes.body);
  return { token: jsonBody.token };
}

export default function(data) {
  const headers = {
    'Authorization': `Bearer ${data.token}`,
    'Content-Type': 'application/json',
  };

  const res = http.get(`${BASE_URL}/employee`, { headers });

  check(res, {
    'status 200': (r) => r.status === 200,
    'not timed out': (r) => r.timings.duration < 30000, // 30 second timeout
  });

  sleep(1);
}
