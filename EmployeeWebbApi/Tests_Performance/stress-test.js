import http from 'k6/http';
import { check, sleep } from 'k6';

/**
 * TEST DE STRESS - Déterminer la limite du système
 * Objectif: Trouver le point de rupture de l'application
 * On augmente progressivement la charge jusqu'à ce que le système échoue
 */

export const options = {
  stages: [
    { duration: '10s', target: 50 },   // Below normal load
    { duration: '10s', target: 100 },  // Normal load
    { duration: '15s', target: 150 },  // Around breaking point
    { duration: '10s', target: 150 },  // Stay at max
    { duration: '10s', target: 50 },   // Recovery
    { duration: '5s', target: 0 },     // Scale down
  ],
  thresholds: {
    http_req_duration: ['p(99)<3000'], // 99% below 3s (more lenient for stress)
  },
};

const BASE_URL = 'http://localhost:5069/api';

export function setup() {
  const loginRes = http.post(`${BASE_URL}/account/login`, JSON.stringify({
    username: 'admin',
    password: 'Admin@123'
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
