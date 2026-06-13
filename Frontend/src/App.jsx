import React, { useEffect, useState, useRef } from 'react';
import { Canvas, useFrame } from '@react-three/fiber';
import { OrbitControls, Stars } from '@react-three/drei';

// Interactive Celestial Body Component
const CelestialBody = ({ planet, setActivePlanet }) => {
  const meshRef = useRef();
  
  // Animate orbit around the sun
  useFrame(({ clock }) => {
    if (planet.distanceFromSun > 0) {
      const elapsedTime = clock.getElapsedTime();
      meshRef.current.position.x = Math.cos(elapsedTime * planet.orbitalSpeed) * planet.distanceFromSun;
      meshRef.current.position.z = Math.sin(elapsedTime * planet.orbitalSpeed) * planet.distanceFromSun;
      meshRef.current.rotation.y += 1000; // self-rotation
    }
  });

  return (
    <mesh ref={meshRef} onClick={() => setActivePlanet(planet)} castShadow receiveShadow>
      <sphereGeometry args={[planet.radius, 32, 32]} />
      {planet.name === 'Sun' ? (
        <meshBasicMaterial color={planet.color} />
      ) : (
        <meshStandardMaterial color={planet.color} roughness={0.7} metalness={0.2} />
      )}
    </mesh>
  );
};

export default function App() {
  const [planets, setPlanets] = useState([]);
  const [activePlanet, setActivePlanet] = useState(null);

  useEffect(() => {
    fetch('http://localhost:5234/api/planets')
      .then(res => res.json())
      .then(data => {
        setPlanets(data);
        setActivePlanet(data[0]); // Default to Sun
      })
      .catch(err => console.error("Failed to fetch planets:", err));
  }, []);

  return (
    <>
      <div id="canvas-container">
        <Canvas camera={{ position: [0, 15, 25], fov: 45 }}>
          <ambientLight intensity={0.1} />
          <pointLight position={[0, 0, 0]} intensity={100} color="#FFCC00" />
          <Stars radius={100} depth={50} count={5000} factor={4} saturation={0} fade speed={1} />
          
          {planets.map(p => (
            <CelestialBody key={p.id} planet={p} setActivePlanet={setActivePlanet} />
          ))}
          
          <OrbitControls enablePan={true} enableZoom={true} enableRotate={true} />
        </Canvas>
      </div>

      <div className="ui-overlay">
        <header>
          <h1>SOLAR.SYS</h1>
          <div style={{color: 'white', opacity: 0.6}}>Scroll to Zoom � Drag to Rotate � Click to Select</div>
        </header>

        {activePlanet && (
          <div className="info-panel">
            <h2 style={{color: activePlanet.color}}>{activePlanet.name}</h2>
            <p>{activePlanet.description}</p>
            <div style={{marginTop: '1rem', borderTop: '1px solid rgba(255,255,255,0.1)', paddingTop: '1rem'}}>
              <p><strong>Radius Base:</strong> {activePlanet.radius}</p>
              <p><strong>Distance:</strong> {activePlanet.distanceFromSun} AU</p>
            </div>
          </div>
        )}
      </div>
    </>
  );
}
