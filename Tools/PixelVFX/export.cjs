// node Tools/PixelVFX/export.cjs /path/to/pixel-vfx-codex
// https://github.com/888wing/pixel-vfx-codex at 7636ee640563ecdb018e3afb6e8a92f260e4f4bc
// Requires ImageMagick. RGBA PNG bytes avoid Unity import compression on iOS.
const fs = require('fs'), path = require('path'), {execFileSync} = require('child_process');
const src = path.resolve(process.argv[2]), dest = path.join(__dirname, '../../Assets/Resources/BossRoom');
require(src + '/engine/pxfx.js');
require(src + '/engine/kit.js');
fs.copyFileSync(src + '/LICENSE', path.join(dest, 'PixelVFX-LICENSE.txt'));
const attacks = ['ice-shard','arc-ray','azure-sweep','weapon-smear','starfall-storm'];
for (const id of (process.argv[3] === 'attacks' ? attacks : ['sword-rain','phantom-cavalry','thunder-strike',...attacks])) {
  // Change the source geometry before rasterizing. Keep the endpoints, rider
  // trajectories and hit timings intact. Fail if upstream changes the layout.
  let code = fs.readFileSync(path.join(src, 'fx', id + '.js'), 'utf8');
  function adjust(from, to, count = 1) {
    if (code.split(from).length !== count + 1) throw Error(id + ': expected ' + from);
    code = code.split(from).join(to);
  }
  if (id === 'thunder-strike') {
    adjust('VZ = 2.6', 'VZ = 4.15');
    adjust('r: 2.1, h: 3.2', 'r: 2.1, h: 4.55');
  } else if (id === 'sword-rain') {
    adjust('[4.45, 4.0, 3.55]', '[5.45, 5.0, 4.55]', 2);
    adjust('FR = 2.2', 'FR = 3.0');
    adjust('RR[i] * 2.2 * g', 'RR[i] * 3.0 * g');
    adjust('r: 4.8, h: 3.8', 'r: 4.8, h: 5.45');
  } else if (id === 'phantom-cavalry') {
    adjust('G: [-4.35, .2, 1.55]', 'G: [-4.95, .2, 2.06]');
  }
  if (id === 'arc-ray') code = code.slice(0,code.indexOf('// props')) + code.slice(code.indexOf('// surges'));
  if (id === 'azure-sweep' || id === 'weapon-smear') code = code.replace(/this.hero\(p,.*?\);/, '');
  if (id === 'starfall-storm') adjust('p.figure(-5.2, 0, { pose, scale: .7 })','{head:[-5.2,0,1],hand:[-5.2,0,1],handL:[-5.2,0,1]}');
  require('vm').runInThisContext(code, {filename: id + '.js'});
  const d = PXFX.get(id), timing = PXFX.timing(d, {}), v = new PXFX.View(null,240,150);
  v.night = v.transparent = v.noProps = true;
  // Keep the original layout for particles and impacts, skip painting the sample opponents.
  v.api.pawn = v.api.pawnSprite = () => null;
  // Preserve the repo's sky on its own layer behind live units.
  v.api.dummy = v.api.tally = () => null;
  const sky = ['sword-rain','phantom-cavalry'].includes(id) && new PXFX.View(null,240,150);
  if (sky) {
    sky.night = sky.transparent = sky.noProps = true;
    sky.api.pawn = sky.api.pawnSprite = () => null;
    const domain = sky.api.domain.bind(sky.api);
    sky.api.domain = o => domain({...o,keepTransparent:false});
  }
  const count = Math.ceil(timing.length * 20), cols = 8, rows = Math.ceil(count/cols);
  const sheet = Buffer.alloc(cols*rows*240*150*4), header = Buffer.alloc(4+4*count);
  header.writeInt32LE(count);
  const background = sky && Buffer.alloc(sheet.length);
  for (let i=0; i<count; i++) {
    const frame = v.renderAt(d,i/20,timing,{noShake:true});
    if (v.errors) throw Error(id);
    header.writeFloatLE(frame.t,4+i*4);
    const buf = Buffer.from(v.pix.buffer);
    if (sky) {
      sky.renderAt(d,i/20,timing,{noShake:true});
      for (let j=0; j<36000; j++) {
        const x=j%240, y=Math.floor(j/240);
        if (buf[j*4+3] || !(sky.pix[j]>>>24)) continue;
        const fade=Math.min(1,x/40,(239-x)/40,y/20,Math.max(0,(111-y)/25));
        const offset=((Math.floor(i/cols)*150+y)*cols*240+(i%cols)*240+x)*4;
        background.writeUInt32LE(sky.pix[j],offset);
        background[offset+3]=Math.round(220*fade);
      }
    }
    for (let y=0; y<150; y++) {
      const offset = (Math.floor(i/cols)*150+y)*cols+i%cols;
      buf.copy(sheet,offset*960,y*960,(y+1)*960);
    }
  }
  if (sky) {
    const backdrop = execFileSync('convert',['-size',cols*240+'x'+rows*150,'-depth','8','rgba:-','-strip','png32:-'],{input:background,maxBuffer:16000000});
    fs.writeFileSync(path.join(dest,id+'-sky.bytes'),Buffer.concat([header,backdrop]));
  }
  const png = execFileSync('convert',['-size',cols*240+'x'+rows*150,'-depth','8','rgba:-','-strip','png32:-'],{input:sheet,maxBuffer:16000000});
  fs.writeFileSync(path.join(dest,id+'.bytes'),Buffer.concat([header,png]));
}
