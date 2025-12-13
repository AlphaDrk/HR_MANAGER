import http from 'k6/http';
import { check, sleep } from 'k6';
import { Rate } from 'k6/metrics';

/**
 * TEST DE SOAK (Endurance) - Stabilité sur longue durée
 * Objectif: Vérifier qu'il n'y a pas de fuite mémoire ou dégradation progressive
 * Durée: 2 heures avec charge constante
 * 
 * Métriques surveillées:
 * - Temps de réponse (doit rester stable)
 * - Taux d'erreur (doit rester à 0%)
 * - Mémoire serveur (pas d'augmentation continue)
 */

const errorRate = new Rate('errors');

export const options = {
  stages: [
    { duration: '5m', target: 100 },   // Ramp-up: montée progressive
    { duration: '2h', target: 100 },   // Soak: charge constante pendant 2h
    { duration: '5m', target: 0 },     // Ramp-down: descente progressive
  ],
  thresholds: {
    http_req_duration: ['p(95)<500'],    // 95% des requêtes < 500ms
    'http_req_duration{endpoint:getEmployees}': ['p(95)<300'],
    errors: ['rate<0.01'],               // Taux d'erreur < 1%
    http_req_failed: ['rate<0.01'],      // Échecs < 1%
  },
};

const BASE_URL = 'http://localhost:5069/api';

export function setup() {
  console.log('🚀 Starting Soak Test - 2 hour endurance test');
  console.log('📊 Monitoring for memory leaks and performance degradation');
  
  const loginRes = http.post(`${BASE_URL}/account/login`, JSON.stringify({
    email: 'admin@hr.com',
    password: 'Admin123!'
  }), {
    headers: { 'Content-Type': 'application/json' },
  });

  const jsonBody = JSON.parse(loginRes.body);
  return { 
    token: jsonBody.token,
    startTime: new Date()
  };
}

export default function(data) {
  const headers = {
    'Authorization': `Bearer ${data.token}`,
    'Content-Type': 'application/json',
  };

  // Scénario réaliste: mix d'opérations
  const operations = [
    { weight: 50, name: 'getAll', endpoint: '/employee' },
    { weight: 30, name: 'getById', endpoint: '/employee/1' },
    { weight: 15, name: 'search', endpoint: '/employee/search?name=John' },
    { weight: 5, name: 'getDepartments', endpoint: '/department' },
  ];

  // Sélection aléatoire basée sur les poids
  const rand = Math.random() * 100;
  let cumulative = 0;
  let selectedOp = operations[0];
  
  for (const op of operations) {
    cumulative += op.weight;
    if (rand <= cumulative) {
      selectedOp = op;
      break;
    }
  }

  // Exécution requête
  const res = http.get(`${BASE_URL}${selectedOp.endpoint}`, { 
    headers,
    tags: { endpoint: selectedOp.name }
  });

  // Vérifications
  const checks = check(res, {
    'status is 200': (r) => r.status === 200,
    'response time OK': (r) => r.timings.duration < 1000,
    'response has data': (r) => r.body && r.body.length > 0,
  });

  if (!checks) {
    errorRate.add(1);
    console.error(`❌ Check failed for ${selectedOp.name} at ${new Date().toISOString()}`);
  }

  sleep(1 + Math.random() * 2); // Think time: 1-3 secondes
}

export function teardown(data) {
  const endTime = new Date();
  const duration = (endTime - data.startTime) / 1000 / 60; // minutes
  
  console.log('✅ Soak Test Completed');
  console.log(`⏱️  Duration: ${duration.toFixed(2)} minutes`);
  console.log('📈 Check server metrics for:');
  console.log('   - Memory usage trend (should be stable)');
  console.log('   - CPU usage (should not increase)');
  console.log('   - Response times (should not degrade)');
}
